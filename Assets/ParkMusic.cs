using UnityEngine;
using static UnityEngine.Mathf;

public partial class Park
{
    // Two different knocks, with a short contact transient before the resonance.
    static AudioClip Strike(bool key)
    {
        int rate=44100;
        var wave=new float[rate/3];
        var rng=new System.Random(key?42:19);
        float low=0;
        for(int i=0;i<wave.Length;i++)
        {
            float t=i/(float)rate;
            low=.66f*low+.34f*((float)rng.NextDouble()*2-1);
            float a=2*PI*t;
            float ring=key?.24f*Sin(a*1240)+.11f*Sin(a*2153):.38f*Sin(a*204)+.19f*Sin(a*347);
            wave[i]=Min(1,t*1800)*(.6f*low*Exp(-135*t)+ring*Exp(-(key?23:38)*t));
        }
        var clip=AudioClip.Create(key?"Key on rail":"Knuckles on door",wave.Length,1,rate,false);
        clip.SetData(wave,0);
        return clip;
    }

    static AudioClip CarouselWaltz()
    {
        const int rate=22050,step=7350;
        // Six eighth-notes to a bar. The little answer in bar two returns
        // an octave lower before the last two empty beats.
        int[] bass={50,46,53,48,50,46,43,45,50,46,53,48,43,45,50,50};
        int[] third={3,4,4,4,3,4,3,4,3,4,4,4,3,4,3,3};
        int[] tune={
            76,77,81,0,0,77, 74,0,0,0,0,0, 72,0,77,81,0,84, 79,0,0,76,0,0,
            76,77,81,0,0,86, 84,0,81,77,0,0, 79,0,74,70,0,74, 73,0,0,0,0,0,
            0,0,0,69,0,65, 62,0,0,0,0,0, 72,0,77,81,0,0, 79,0,76,72,0,0,
            70,0,74,79,0,0, 76,0,73,69,0,0, 64,65,69,0,65,0, 62,0,0,0,0,0
        };
        var wave=new float[tune.Length*step];
        var samples=new float[96][];
        void Put(int beat,int pitch,float gain)
        {
            if(pitch==0)return;
            if(samples[pitch]==null)
            {
                float hz=440*Pow(2,(pitch-69)/12f);
                var bell=samples[pitch]=new float[rate*2];
                for(int j=0;j<bell.Length;j++)
                {
                    float t=j/(float)rate,a=2*PI*hz*t;
                    float attack=Min(1,t*190)*Clamp01((2-t)*8);
                    bell[j]=attack*Exp(-2.6f*t)*(.64f*Sin(a)+.26f*Sin(a*1.002f)+.23f*Exp(-4*t)*Sin(a*2.01f)+.11f*Exp(-8*t)*Sin(3.996f*a));
                }
            }
            var noteData=samples[pitch];
            for(int j=0;j<noteData.Length;j++)wave[(beat*step+j)%wave.Length]+=gain*noteData[j];
        }
        for(int i=0;i<tune.Length;i++)Put(i,tune[i],.32f);
        for(int m=0;m<15;m++)
        {
            Put(m*6,bass[m],.25f);
            Put(m*6+2,bass[m]+7,.12f);
            Put(m*6+3,bass[m]+12+third[m],.115f);
            if(m%2==0)Put(m*6+5,bass[m]+12,.079f);
        }
        var song=AudioClip.Create("Two knocks • carousel waltz",wave.Length,1,rate,false);
        song.SetData(wave,0);
        return song;
    }
}
