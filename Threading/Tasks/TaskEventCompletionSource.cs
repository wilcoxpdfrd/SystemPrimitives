// Copyright(c) 2023 AllVerge.net / Paul Wilcox

using System;
using System.Threading.Tasks;

public class TaskEventCompletionSource
{
    private Action<EventHandler> unsubscribe;

    private TaskCompletionSource<(object, EventArgs)> tcs = new TaskCompletionSource<(object, EventArgs)>();

    public Task<(object, EventArgs)> EventTask => tcs.Task;

    public TaskEventCompletionSource(Action<EventHandler> subscribe, Action<EventHandler> unsubscribe)
    {
        subscribe(HandleEvent);
        this.unsubscribe = unsubscribe;
    }

    public void HandleEvent(object sender, EventArgs eventArgs)
    {
        tcs.SetResult((sender, eventArgs));
        unsubscribe(HandleEvent);
    }
}
