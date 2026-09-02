using System;
using System.IO;
using System.Media;
using System.Threading;
using System.Threading.Tasks;

namespace twenty.Services
{
    public static class SoundService
    {
        private static CancellationTokenSource? _cts;
        private static byte[]? _cachedChimeWav;

        private static byte[] CreateChimeWav()
        {
            if (_cachedChimeWav != null) return _cachedChimeWav;

            int sampleRate = 44100;
            // Tone 1: 523.25 Hz (C5) for 150ms
            // Pause: 30ms
            // Tone 2: 659.25 Hz (E5) for 220ms
            int t1Samples = (int)(sampleRate * 0.15);
            int pauseSamples = (int)(sampleRate * 0.03);
            int t2Samples = (int)(sampleRate * 0.22);
            int totalSamples = t1Samples + pauseSamples + t2Samples;

            short[] samples = new short[totalSamples];

            // Render Tone 1 with smooth fade envelope
            for (int i = 0; i < t1Samples; i++)
            {
                double t = (double)i / sampleRate;
                double env = Math.Sin(Math.PI * i / t1Samples); // smooth half-sine bell curve
                double sample = Math.Sin(2 * Math.PI * 523.25 * t) * env * 0.35; // gentle volume
                samples[i] = (short)(sample * short.MaxValue);
            }

            // Pause is zero samples

            // Render Tone 2 with smooth fade envelope
            for (int i = 0; i < t2Samples; i++)
            {
                double t = (double)i / sampleRate;
                double env = Math.Sin(Math.PI * i / t2Samples);
                double sample = Math.Sin(2 * Math.PI * 659.25 * t) * env * 0.35;
                samples[t1Samples + pauseSamples + i] = (short)(sample * short.MaxValue);
            }

            // Build standard 44-byte RIFF WAV
            using var ms = new MemoryStream();
            using var writer = new BinaryWriter(ms);

            int subchunk2Size = totalSamples * 2; // 16-bit mono = 2 bytes per sample
            int chunkSize = 36 + subchunk2Size;

            writer.Write("RIFF"u8.ToArray());
            writer.Write(chunkSize);
            writer.Write("WAVE"u8.ToArray());
            writer.Write("fmt "u8.ToArray());
            writer.Write(16); // Subchunk1Size for PCM
            writer.Write((short)1); // AudioFormat = PCM
            writer.Write((short)1); // NumChannels = Mono
            writer.Write(sampleRate);
            writer.Write(sampleRate * 2); // ByteRate
            writer.Write((short)2); // BlockAlign
            writer.Write((short)16); // BitsPerSample
            writer.Write("data"u8.ToArray());
            writer.Write(subchunk2Size);

            foreach (var s in samples)
            {
                writer.Write(s);
            }

            _cachedChimeWav = ms.ToArray();
            return _cachedChimeWav;
        }

        public static void PlayChime()
        {
            Task.Run(() =>
            {
                try
                {
                    byte[] wav = CreateChimeWav();
                    using var ms = new MemoryStream(wav);
                    using var player = new SoundPlayer(ms);
                    player.Play();
                }
                catch
                {
                    try
                    {
                        SystemSounds.Asterisk.Play();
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
                        await Task.Delay(10000, token);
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
