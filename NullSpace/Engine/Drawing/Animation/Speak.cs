namespace NullSpace
{
    public partial class NullSpace
    {
        // public partial class DialogScreen
        // {
        //     Element AnimateSpeech(string speech, DTSpriteFont font, bool shake = false)
        //     {
        //         if (shake)
        //         {
        //             CompoundElement result = new CompoundElement();
        //
        //             for (int i = 0; i < speech.Length; i++)
        //             {
        //                 Text chara = new Text(speech[i] + "", font, result.Right());
        //                 chara.Visible = false;
        //                 SetTimeout(delegate
        //                 {
        //                     chara.Visible = true;
        //                 }, i * 36);
        //
        //                 long offset = Random.Next(2000);
        //                 Animations["ui_dialog_text1" + Hash++] = new CustomAnimation(0, delegate
        //                 {
        //                     long ms = this.MSElapsed + offset;
        //
        //                     chara.Offsets["shake1"] = new Offset(
        //                         (float)Math.Cos(ms * 50 * .001f) * -4,
        //                         (float)Math.Cos(ms * 40 * .001f) * -5);
        //                 });
        //                 result.Add(chara);
        //                 result.Resize();
        //             }
        //
        //             return result;
        //         }
        //         else
        //         {
        //             Text result = new Text("", font);
        //             Animations["ui_dialog_text" + Hash++] = new SpeakAnimation(result, speech);
        //
        //             return result;
        //         }
        //     }
        // }

        public class SpeakAnimation : Animation
        {
            string FinalText = "";

            public double LetterPeriod = 32;
            public double SpacePeriod = 24;
            public double PunctuationPeriod = 36;
            int StringIndex;

            public SpeakAnimation(Element target, string finalText, Action callback = null)
            {
                Target = target;
                FinalText = finalText;

                Callback = callback;

                target.Animations.Add(this);
            }

            public override void Tick(float timeStep)
            {
                double dt = timeStep;
                Elapsed += dt;

                if (StringIndex >= FinalText.Length)
                {
                    Complete();
                    return;
                }                    

                char nextChar = FinalText[StringIndex];
                char prevChar = 'a';
                if (StringIndex > 0)
                    prevChar = FinalText[StringIndex - 1];

                if (prevChar == ' ')
                {
                    if (Elapsed >= SpacePeriod)
                    {
                        Elapsed -= SpacePeriod;
                        ((Text)Target).String += nextChar;

                        StringIndex++;
                    }
                }
                else if (prevChar == ',' || prevChar == '?' || prevChar == '.' || prevChar == '!')
                {
                    if (Elapsed >= PunctuationPeriod)
                    {
                        Elapsed -= PunctuationPeriod;
                        ((Text)Target).String += nextChar;

                        StringIndex++;
                    }
                }
                else
                {
                    if (Elapsed >= LetterPeriod)
                    {
                        Elapsed -= LetterPeriod;
                        ((Text)Target).String += nextChar;

                        StringIndex++;
                    }
                }

                Target.Resize();
            }

            public override void Complete()
            {
                ((Text)Target).String = FinalText;
                Over = true;
                Running = false;
                Target.Animations.Remove(this);
            }
        }
    }
}
