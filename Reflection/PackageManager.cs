using NuGet.Common;
using NuGet.Configuration;
using NuGet.Frameworks;
using NuGet.Packaging;
using NuGet.Packaging.Core;
using NuGet.Packaging.Signing;
using NuGet.Protocol;
using NuGet.Protocol.Core.Types;
using NuGet.Resolver;
using NuGet.Versioning;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Reflection
{
    /// <summary>
    /// Package Manager
    /// </summary>
    /// <seealso cref="https://martinbjorkstrom.com/posts/2018-09-19-revisiting-nuget-client-libraries"/>
    public class PackageManager
    {
        private static ISettings settings = Settings.LoadDefaultSettings(root: null);
        private static IPackageSourceProvider packageSourceProvider = new PackageSourceProvider(settings);
        private static String packagesPath = null;

        private static string PackagesPath
        {
            get
            {
                if (packagesPath == null)
                {
                    packagesPath = Environment.GetEnvironmentVariable("DOTNET_PACKAGES");

                    if (packagesPath == null)

                        packagesPath = $"{Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)}{Path.DirectorySeparatorChar}.nuget{Path.DirectorySeparatorChar}packages";
                }

                return packagesPath;
            }
        }

        public static void AddPackageSource(String name)
        {
            // ToDo: Get source template from configuration ...

            String source = $@"C:\git-repos\AllVerge\{name}\bin\Debug";

            AddPackageSource(source, name);
        }
        
        public static void AddPackageSource(String source, String name)
        {
            // ToDo: lock around add range ...
            lock (packageSourceProvider)
            
                packageSourceProvider.AddPackageSource(new PackageSource(source, name));
        }

        public static async Task<(String PackageInfo, String PackagePath)> RefreshPackageAsync(String packageId, String packageVersion, String framework)
        {
            ILogger logger = NullLogger.Instance;
            var nugetPackageVersion = NuGetVersion.Parse(packageVersion);
            var nuGetFramework = NuGetFramework.ParseFolder(framework);
            SourceRepository[] repositories;
            lock (packageSourceProvider)
            {
                repositories = new SourceRepositoryProvider(packageSourceProvider, Repository.Provider.GetCoreV3()).GetRepositories().ToArray();
            }

            String packagePath = null;
            String packageType = null;
            NuGetFramework nearest = null;

            using (var cacheContext = new SourceCacheContext())
            {
                var availablePackages = new HashSet<SourcePackageDependencyInfo>(PackageIdentityComparer.Default);
                await GetPackageDependencies(
                    new PackageIdentity(packageId, nugetPackageVersion),
                    nuGetFramework, cacheContext, logger, repositories, availablePackages);

                var resolverContext = new PackageResolverContext(
                    DependencyBehavior.Lowest,
                    new[] { packageId },
                    Enumerable.Empty<string>(),
                    Enumerable.Empty<PackageReference>(),
                    Enumerable.Empty<PackageIdentity>(),
                    availablePackages,
                    repositories.Select(s => s.PackageSource),
                    logger);

                var resolver = new PackageResolver();
                var packagesToInstall = resolver.Resolve(resolverContext, CancellationToken.None)
                    .Select(p => availablePackages.Single(a => PackageIdentityComparer.Default.Equals(a, p)));
                var packagePathResolver = new PackagePathResolver(PackagesPath);
                var packageExtractionContext = new PackageExtractionContext(
                    PackageSaveMode.Defaultv3,
                    XmlDocFileSaveMode.None,
                    ClientPolicyContext.GetClientPolicy(settings, logger),
                    logger);
                var frameworkReducer = new FrameworkReducer();

                foreach (var packageToInstall in packagesToInstall)
                {
                    var flag = (packageToInstall.Id == packageId && packageToInstall.Version.ToFullString() == packageVersion);

                    PackageReaderBase packageReader;
                    var installedPath = packagePathResolver.GetInstalledPath(packageToInstall);
                    if (installedPath == null)
                    {
                        var downloadResource = await packageToInstall.Source.GetResourceAsync<DownloadResource>(CancellationToken.None);
                        var downloadResult = await downloadResource.GetDownloadResourceResultAsync(
                            packageToInstall,
                            new PackageDownloadContext(cacheContext),
                            SettingsUtility.GetGlobalPackagesFolder(settings),
                            logger, CancellationToken.None);

                        await PackageExtractor.ExtractPackageAsync(
                            downloadResult.PackageSource,
                            downloadResult.PackageStream,
                            packagePathResolver,
                            packageExtractionContext,
                            CancellationToken.None);

                        if (flag)
                            
                            packagePath = packagePathResolver.GetInstalledPath(packageToInstall);

                        packageReader = downloadResult.PackageReader;
                    }
                    else
                    {
                        if (flag)

                            packagePath = installedPath;

                        packageReader = new PackageFolderReader(installedPath);
                    }

                    if (flag)
                    {
                        var libItems = packageReader.GetLibItems();

                        if (nuGetFramework.IsAgnostic)
                            nearest = libItems.Select(i => i.TargetFramework).FirstOrDefault();
                        else
                            nearest = frameworkReducer.GetNearest(nuGetFramework, libItems.Select(x => x.TargetFramework));

                        if (nearest != null)

                            packageType = "lib";

                        else
                        {
                            // ToDo: packageReader.GetReferenceItems(), packageReader.GetFrameworkItems() ?

                            throw new NotImplementedException("lib alternatives ...");
                        }
                    }
                }

                return ($"{packageId}/{packageVersion}/{nearest.GetShortFolderName()}", $"{packagePath}\\{packageType}\\{nearest.GetShortFolderName()}\\{packageId}.dll");
            }


            async Task GetPackageDependencies(PackageIdentity package,
                NuGetFramework nugetFramework,
                SourceCacheContext cacheContext,
                ILogger dependancyLogger,
                SourceRepository[] _repositories,
                ISet<SourcePackageDependencyInfo> availablePackages)
            {
                if (availablePackages.Contains(package)) return;

                foreach (var sourceRepository in _repositories)
                {
                    var dependencyInfoResource = await sourceRepository.GetResourceAsync<DependencyInfoResource>();
                    var dependencyInfo = await dependencyInfoResource.ResolvePackage(
                        package, nugetFramework, cacheContext, dependancyLogger, CancellationToken.None);

                    if (dependencyInfo == null) continue;

                    availablePackages.Add(dependencyInfo);
                    foreach (var dependency in dependencyInfo.Dependencies)
                    {
                        await GetPackageDependencies(
                            new PackageIdentity(dependency.Id, dependency.VersionRange.MinVersion),
                            nugetFramework, cacheContext, dependancyLogger, _repositories, availablePackages);
                    }
                }
            }
        }

        /// <summary>
        /// Attempts to get the <see cref="AssemblyName"/> for the <see cref="Assembly"/> in the 
        /// local nuget cache (downloading it if necessary) for the <paramref name="packageId"/> 
        /// and <paramref name="packageVersion"/>.  Returns true if successful, otherwise false.
        /// </summary>
        /// <param name="packageId"></param>
        /// <param name="packageVersion"></param>
        /// <returns></returns>
        public static async Task<(String PackageKey, AssemblyName AssemblyName)> GetAssemblyNameAsync(String packageId, String packageVersion, String framework)
        {
            (String PackageInfo, String PackagePath) package = await PackageManager.RefreshPackageAsync(packageId, packageVersion, framework);

            AssemblyName assemblyName;

            if (File.Exists(package.PackagePath ?? String.Empty))
            {
                assemblyName = AssemblyName.GetAssemblyName(package.PackagePath);

                assemblyName.CodeBase = package.PackagePath;
            }
            else

                assemblyName = null;

            return (package.PackageInfo, assemblyName);
        }
    }
}
