using System;
using System.Threading;
using System.Threading.Tasks;

namespace TAG.Networking.DockerRegistry.Model
{
    public class ReadOnlyStorageHandle : IAsyncDisposable
    {
        // Semaphore coming from Waher.Runtime.Threading.Semaphore
        private Waher.Runtime.Threading.Semaphore? semaphore;
        public ReadOnlyDockerStorage Storage { get; }

        public ReadOnlyStorageHandle(DockerStorage Storage, Waher.Runtime.Threading.Semaphore Semaphore)
        {
            this.Storage = new ReadOnlyDockerStorage(Storage);
            this.semaphore = Semaphore;
        }

        // Dispose pattern with finalizer to avoid leaving semaphore held.
        public async ValueTask DisposeAsync()
        {
            GC.SuppressFinalize(this);

            Waher.Runtime.Threading.Semaphore? s = Interlocked.Exchange(ref this.semaphore, null);
            if (!(s is null))
                await s.DisposeAsync();
        }

        ~ReadOnlyStorageHandle()
        {
            Waher.Runtime.Threading.Semaphore? s = Interlocked.Exchange(ref this.semaphore, null);
            s?.DisposeAsync();  // Cannot be awaited in a finalizer.
        }
    }
}
