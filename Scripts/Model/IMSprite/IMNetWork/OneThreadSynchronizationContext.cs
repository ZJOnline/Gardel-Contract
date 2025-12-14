using System;
using System.Collections.Concurrent;
using System.Threading;

namespace IMModel
{
    public class OneThreadSynchronizationContext : SynchronizationContext
	{
		//public static OneThreadSynchronizationContext Instance { get; private set; } = new OneThreadSynchronizationContext();

        private static OneThreadSynchronizationContext _Instance = null;
        private OneThreadSynchronizationContext()
        {
        }
        public static OneThreadSynchronizationContext Instance
        {
            get
            {
                //IMLog.Log("OneThreadSynchronizationContext ManagedThreadId: " + System.Threading.Thread.CurrentThread.ManagedThreadId);
                if (_Instance == null)
                {
                    _Instance = new OneThreadSynchronizationContext();
                }
                return _Instance;
            }
            private set
            {
                _Instance = value;
            }
        }

        private readonly int mainThreadId = Thread.CurrentThread.ManagedThreadId;

		// 线程同步队列,发送接收socket回调都放到该队列,由poll线程统一执行
		private readonly ConcurrentQueue<Action> queue = new ConcurrentQueue<Action>();

		private Action a;

		public void Update()
		{
            if (this.queue.Count > 0)
            {
                while (this.queue.TryDequeue(out a))
                {
                    a();
                }
            }
        }

		public override void Post(SendOrPostCallback callback, object state)
		{
			if (Thread.CurrentThread.ManagedThreadId == this.mainThreadId)
			{
				callback(state);
				return;
			}

            //switch (((System.Net.Sockets.SocketAsyncEventArgs)state).LastOperation)
            //{
            //    case System.Net.Sockets.SocketAsyncOperation.Connect:
            //        IMLog.LogError("Connect aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa");
            //        break;
            //    case System.Net.Sockets.SocketAsyncOperation.Receive:
            //        IMLog.LogError("Receive aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa");
            //        break;
            //    case System.Net.Sockets.SocketAsyncOperation.Send:
            //        IMLog.LogError("Send aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa");
            //        break;
            //}
            
            this.queue.Enqueue(() => { callback(state); });
		}

        public void Dispose()
        {
            Instance = null;
        }
    }
}
