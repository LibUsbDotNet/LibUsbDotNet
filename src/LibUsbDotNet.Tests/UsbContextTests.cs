using LibUsbDotNet.LibUsb;
using System;
using System.Runtime.CompilerServices;
using Xunit;

namespace LibUsbDotNet.Tests;

public class UsbContextTests
{
    [Fact]
    public void DisposeAfterFailedConstructor()
    {
        // When the constructor throws before any field is assigned, the finalizer
        // still runs Dispose on the partly constructed object (#328).
        var context = (UsbContext)RuntimeHelpers.GetUninitializedObject(typeof(UsbContext));
        GC.SuppressFinalize(context);

        var exception = Record.Exception(context.Dispose);

        Assert.Null(exception);
        Assert.True(context.IsDisposed);
    }
}
