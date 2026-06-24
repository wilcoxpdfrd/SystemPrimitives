// Copyright(c) 2023 AllVerge.net / Paul Wilcox

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Threading.Tasks
{
	internal interface ITaskCompletionAction
	{
		void RemoveTask(Task completingTask);
	}
}
