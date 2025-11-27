// See https://aka.ms/new-console-template for more information

Console.WriteLine("Main Thread: " + Thread.CurrentThread.ManagedThreadId);

await Task.Run(() =>
{
  Console.WriteLine("ThreadPool Thread: " + Thread.CurrentThread.ManagedThreadId);
});

await Task.Run(() =>
{
  Console.WriteLine("ThreadPool Thread: " + Thread.CurrentThread.ManagedThreadId);
});

await Task.Run(() =>
{
  Console.WriteLine("ThreadPool Thread: " + Thread.CurrentThread.ManagedThreadId);
});

await Task.Run(() =>
{
  Console.WriteLine("ThreadPool Thread: " + Thread.CurrentThread.ManagedThreadId);
});
