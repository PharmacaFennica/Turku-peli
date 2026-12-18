using Godot;
using ProjektAura.Core.Autoloads;
using System;

namespace ProjektAura.Expansions.Tuomiokirkko;

/// <summary>Local coordinates match TuomiokirkkoBlockBuilder. No external audio files required.</summary>
public partial class TuomiokirkkoAudioAmbience : Node3D
{
    [Export] public AudioStream? RiverStream { get; set; }
    [Export] public AudioStream? WindStream { get; set; }
    [Export] public AudioStream? BellStream { get; set; }

    private const int Rate = 16000;
    private AudioStreamPlayer3D _bell = null!;
    private EventBus? _bus;
    private int _lastHour = -1;

    public override void _Ready()
    {
        Source("Aurajoki", new(-54, -1.35f, 8), RiverStream ?? Bed(true), 10, 52, -7, true);
        Source("AutumnWind", new(-26, 4, -5), WindStream ?? Bed(false), 17, 68, -11, true);
        _bell = Source("CathedralBell", new(26, 29, 0), BellStream ?? Strike(), 34, 180, -6, false);
        _bus = EventBus.Instance;
        if (_bus != null) _bus.WorldTimeTick += OnTick;
        else GD.PushWarning("TuomiokirkkoAudioAmbience: EventBus missing, bell disabled.");
    }

    public override void _ExitTree()
    {
        if (_bus != null && IsInstanceValid(_bus)) _bus.WorldTimeTick -= OnTick;
        _bus = null;
    }

    private void OnTick(int year, int hour, int minute)
    {
        if (minute != 0) { _lastHour = -1; return; }
        if (_lastHour == hour) return;
        _lastHour = hour;
        _bell.Play();
    }

    private AudioStreamPlayer3D Source(string name, Vector3 position, AudioStream stream,
        float unit, float range, float db, bool loop)
    {
        var player = new AudioStreamPlayer3D
        {
            Name = name, Position = position, Stream = stream, UnitSize = unit,
            MaxDistance = range, VolumeDb = db, MaxPolyphony = 1
        };
        AddChild(player);
        if (loop)
        {
            player.Finished += () => player.Play();
            player.Play();
        }
        return player;
    }

    // Band-limited gusts and short resonant splashes. Crossfade the extra second
    // into the beginning so the loop continues without a discontinuity.
    private static AudioStreamWav Bed(bool river)
    {
        int length = Rate * (river ? 9 : 13);
        var samples = new float[length + Rate];
        var random = new Random(river ? 1911 : 1912);
        float slow = 0, fast = 0, splash = 0, pitch = 0, phase = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float t = i / (float)Rate;
            float noise = random.NextSingle() * 2 - 1;
            fast += (noise - fast) * (river ? .48f : .092f);
            slow += (noise - slow) * (river ? .065f : .024f);
            float swell = .69f + .19f * MathF.Sin(t * 1.52f) + .11f * MathF.Sin(t * 3.63f);
            float sample = (fast - slow) * swell * (river ? .48f : 1.45f);
            if (river)
            {
                if (random.NextSingle() < .00065f)
                {
                    splash = .035f + random.NextSingle() * .12f;
                    pitch = (.09f + random.NextSingle() * .38f);
                }
                phase += pitch;
                pitch *= 1.00021f;
                splash *= .9982f;
                sample += splash * MathF.Sin(phase);
            }
            samples[i] = sample;
        }
        for (int i = 0; i < Rate; i++)
            samples[i] = Mathf.Lerp(samples[length + i], samples[i], i / (float)Rate);
        return Pcm(samples, length, true);
    }

    private static AudioStreamWav Strike()
    {
        var samples = new float[Rate * 7];
        // Hum, prime, minor third, fifth, nominal and metallic upper partials.
        foreach (var (hz, gain, decay) in new (float, float, float)[] {
            (109, .17f, .82f), (220, .29f, .97f), (263, .17f, 1.2f),
            (331, .09f, 1.5f), (443, .12f, 1.8f), (681, .07f, 3), (987, .06f, 6) })
        {
            float attenuation = MathF.Exp(-decay / Rate);
            float amplitude = gain;
            for (int i = 0; i < samples.Length; i++)
            {
                samples[i] += amplitude * MathF.Sin(MathF.Tau * hz / Rate * i);
                amplitude *= attenuation;
            }
        }
        for (int i = 0; i < 160; i++)
        {
            samples[i] *= i / 160f;
            samples[samples.Length - 1 - i] *= i / 160f;
        }
        return Pcm(samples, samples.Length, false);
    }

    private static AudioStreamWav Pcm(float[] samples, int length, bool loop)
    {
        byte[] bytes = new byte[length * 2];
        for (int i = 0; i < length; i++)
        {
            short s = (short)(Math.Clamp(samples[i], -1, 1) * 32767);
            bytes[2 * i] = (byte)s;
            bytes[2 * i + 1] = (byte)(s >> 8);
        }
        return new AudioStreamWav {
            Format = AudioStreamWav.FormatEnum.Format16Bits, MixRate = Rate,
            Stereo = false, Data = bytes, LoopEnd = length,
            LoopMode = loop ? AudioStreamWav.LoopModeEnum.Forward : AudioStreamWav.LoopModeEnum.Disabled
        };
    }
}
