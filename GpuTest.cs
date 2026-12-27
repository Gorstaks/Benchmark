using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace GorstakBenchmark
{
    // One score unit is one million 32-bit xorshift steps per second.
    internal static class GpuTest
    {
        const string Lib = "OpenCL.dll";
        const int Count = 262144, Steps = 512, Runs = 12;
        const string Source = @"__kernel void bench(__global uint *output) {
            uint x = get_global_id(0) + 1;
            for (int i = 0; i < 512; ++i) {
                x ^= x << 13; x ^= x >> 17; x ^= x << 5;
            }
            output[get_global_id(0)] = x;
        }";

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern int clGetPlatformIDs(uint count, [Out] IntPtr[] ids, out uint found);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern int clGetDeviceIDs(IntPtr platform, ulong type, uint count, [Out] IntPtr[] devices, out uint found);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern int clGetDeviceInfo(IntPtr device, uint key, IntPtr size, StringBuilder value, IntPtr length);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern IntPtr clCreateContext(IntPtr properties, uint count, ref IntPtr device, IntPtr callback, IntPtr data, out int error);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern IntPtr clCreateCommandQueue(IntPtr context, IntPtr device, ulong flags, out int error);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern IntPtr clCreateProgramWithSource(IntPtr context, uint count, [MarshalAs(UnmanagedType.LPArray, ArraySubType=UnmanagedType.LPStr)] string[] source, IntPtr lengths, out int error);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern int clBuildProgram(IntPtr program, uint count, ref IntPtr device, string options, IntPtr callback, IntPtr data);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern IntPtr clCreateKernel(IntPtr program, string name, out int error);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern IntPtr clCreateBuffer(IntPtr context, ulong flags, IntPtr size, IntPtr host, out int error);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern int clSetKernelArg(IntPtr kernel, uint index, IntPtr size, ref IntPtr buffer);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern int clEnqueueNDRangeKernel(IntPtr queue, IntPtr kernel, uint dim, IntPtr offset, ref IntPtr global, IntPtr local, uint wait, IntPtr events, IntPtr result);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern int clFinish(IntPtr queue);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern int clEnqueueReadBuffer(IntPtr queue, IntPtr buffer, uint blocking, IntPtr offset, IntPtr size, [Out] uint[] output, uint wait, IntPtr events, IntPtr result);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern int clReleaseMemObject(IntPtr buffer);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern int clReleaseKernel(IntPtr kernel);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern int clReleaseProgram(IntPtr program);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern int clReleaseCommandQueue(IntPtr queue);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib)] static extern int clReleaseContext(IntPtr context);

        static void Check(int error)
        {
            if (error != 0) throw new InvalidOperationException("OpenCL error " + error);
        }

        internal static double Run(out string name)
        {
            name = "Unavailable";
            var platforms = new IntPtr[32];
            uint count;
            Check(clGetPlatformIDs(32, platforms, out count));
            foreach (var platform in platforms)
            {
                if (platform == IntPtr.Zero) break;
                var devices = new IntPtr[16];
                // CL_DEVICE_TYPE_GPU only. CPU and default devices are excluded.
                if (clGetDeviceIDs(platform, 4, 16, devices, out count) != 0) continue;
                foreach (var device in devices)
                {
                    if (device == IntPtr.Zero) break;
                    try
                    {
                        var label = new StringBuilder(512);
                        Check(clGetDeviceInfo(device, 0x102B, (IntPtr)512, label, IntPtr.Zero));
                        double score = Measure(device);
                        name = label.ToString();
                        return score;
                    }
                    catch (InvalidOperationException ex) { Debug.WriteLine(ex.Message); }
                }
            }
            return 0;
        }

        static double Measure(IntPtr device)
        {
            IntPtr z = IntPtr.Zero, ctx = z, queue = z, program = z, kernel = z, buffer = z;
            IntPtr size = (IntPtr)(Count * 4), global = (IntPtr)Count;
            int error;
            try
            {
                ctx = clCreateContext(z, 1, ref device, z, z, out error);
                Check(error);
                queue = clCreateCommandQueue(ctx, device, 0, out error);
                Check(error);
                program = clCreateProgramWithSource(ctx, 1, new[] { Source }, z, out error);
                Check(error);
                Check(clBuildProgram(program, 1, ref device, null, z, z));
                kernel = clCreateKernel(program, "bench", out error);
                Check(error);
                buffer = clCreateBuffer(ctx, 2, size, z, out error);
                Check(error);
                Check(clSetKernelArg(kernel, 0, (IntPtr)IntPtr.Size, ref buffer));
                Check(clEnqueueNDRangeKernel(queue, kernel, 1, z, ref global, z, 0, z, z));
                Check(clFinish(queue));
                var timer = Stopwatch.StartNew();
                for (int i = 0; i < Runs; i++)
                    Check(clEnqueueNDRangeKernel(queue, kernel, 1, z, ref global, z, 0, z, z));
                Check(clFinish(queue));
                timer.Stop();

                var output = new uint[Count];
                Check(clEnqueueReadBuffer(queue, buffer, 1, z, size, output, 0, z, z));
                for (int i = 0; i < Count; i += 4093)
                {
                    uint x = (uint)i + 1;
                    for (int j = 0; j < Steps; j++)
                    {
                        x ^= x << 13;
                        x ^= x >> 17;
                        x ^= x << 5;
                    }
                    if (output[i] != x) throw new InvalidOperationException("GPU output mismatch");
                }
                return Math.Round((double)Count * Steps * Runs / timer.Elapsed.TotalSeconds / 1e6, 2);
            }
            finally
            {
                if (buffer != z) clReleaseMemObject(buffer);
                if (kernel != z) clReleaseKernel(kernel);
                if (program != z) clReleaseProgram(program);
                if (queue != z) clReleaseCommandQueue(queue);
                if (ctx != z) clReleaseContext(ctx);
            }
        }
    }
}
