using System;

namespace ca2215
{
    public class TypeA : IDisposable
    {
        private bool _disposed;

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
                // Dispose managed resources owned by TypeA.
            }

            // Free unmanaged resources owned by TypeA, if any.

            _disposed = true;
        }
    }

    // Violates CA2215 because it does not call base.Dispose(disposing)
    public class ViolatingTypeB : TypeA
    {
        private bool _disposed;

        protected override void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (disposing)
            {
                // Dispose managed resources owned by ViolatingTypeB.
            }

            _disposed = true;

            // Missing call to base.Dispose(disposing)
        }
    }

    // Fixes the violation by properly calling base.Dispose(disposing)
    public class CorrectTypeB : TypeA
    {
        private bool _disposed;

        protected override void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (disposing)
            {
                // Dispose managed resources owned by CorrectTypeB.
            }

            _disposed = true;

            // Call base class Dispose to ensure base resources are released.
            base.Dispose(disposing);
        }
    }
}
