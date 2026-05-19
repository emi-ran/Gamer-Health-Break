using System;
using System.Threading;
using System.Threading.Tasks;

namespace twenty.Services
{
    public static class SoundService
    {
        private static CancellationTokenSource? _cts;

        public static void PlayChime()
        {
            Task.Run(() =>
            {
                try
                {
                    Console.Beep(880, 150);
                    Thread.Sleep(50);
                    Console.Beep(1200, 200);
                }
                catch
                {
                    // Fallback to system sounds if console beep is unavailable
                    try
                    {
                        System.Media.SystemSounds.Asterisk.Play();
                    }
                    catch { }
                }
            });
        }

        public static void StartRepeating()
        {
            StopRepeating();
            _cts = new CancellationTokenSource();
            var token = _cts.Token;
            Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    PlayChime();
                    try
                    {
                        await Task.Delay(8000, token);
                    }
                    catch (TaskCanceledException)
                    {
                        break;
                    }
                }
            }, token);
        }

        public static void StopRepeating()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
        }
    }
}
