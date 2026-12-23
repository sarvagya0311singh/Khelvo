using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// Makes the four sounds once and plays them. The app turns all sound off when the player's Sound
    /// setting is off, so nothing needs to be checked here.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class SkySounds : MonoBehaviour
    {
        private AudioSource source;
        private AudioClip start;
        private AudioClip perfect;
        private AudioClip cut;
        private AudioClip miss;

        public void PlayStart() => source.PlayOneShot(start);
        public void PlayPerfect() => source.PlayOneShot(perfect);
        public void PlayCut() => source.PlayOneShot(cut);
        public void PlayMiss() => source.PlayOneShot(miss);

        // Every number here comes from section 8 of the spec.
        private void Awake()
        {
            source = GetComponent<AudioSource>();
            int rate = AudioSettings.outputSampleRate;
            start = Clip("Start", rate, new ToneMaker(0.08, rate).Sine(880, 660, 0.06, 0.08));
            perfect = Clip("Perfect", rate, new ToneMaker(0.75, rate)
                .Sine(660, 660, 0.35, 0.12)
                .Sine(990, 990, 0.45, 0.10, 0.11)
                .Sine(1320, 1320, 0.5, 0.06, 0.22));
            cut = Clip("Cut", rate, new ToneMaker(0.07, rate)
                .Click(0.03, 2600, 3, 0.28)
                .Sine(1900, 1500, 0.05, 0.096));
            miss = Clip("Miss", rate, new ToneMaker(0.27, rate).Buzz(220, 110, 0.25, 0.06));
        }

        private void OnDestroy()
        {
            Destroy(start);
            Destroy(perfect);
            Destroy(cut);
            Destroy(miss);
        }

        private static AudioClip Clip(string clipName, int rate, ToneMaker tone)
        {
            AudioClip clip = AudioClip.Create(clipName, tone.Samples.Length, 1, rate, false);
            clip.SetData(tone.Samples, 0);
            return clip;
        }
    }
}
