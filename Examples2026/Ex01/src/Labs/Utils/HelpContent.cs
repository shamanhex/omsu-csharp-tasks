using Microsoft.Win32.SafeHandles;

namespace Labs.Utils
{
    public class HelpContent : IDisposable
    {
        private const string DefaultFileName = "content/help.txt";

        private readonly StreamReader _reader;

        private readonly SafeFileHandle _fileHandle;

        private bool _disposed = false;

        public HelpContent(string fileName = DefaultFileName)
        {
            string fullPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, fileName));

            _reader = new StreamReader(fullPath);
            _fileHandle = File.OpenHandle(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        }

        public string ReadAll()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return _reader.ReadToEnd();
        }

        ~HelpContent()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (disposing)
            {
                _reader?.Dispose();
            }

            _fileHandle?.Dispose();

            _disposed = true;
        }
    }
}
