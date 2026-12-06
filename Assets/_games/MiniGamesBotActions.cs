using System.Collections;
using Antura.Core;
using Antura.Helpers;
using Antura.Minigames.Balloons;
using Antura.Minigames.Egg;
using Antura.Minigames.FastCrowd;
using Antura.UI;
using UnityEngine;

namespace Antura.Minigames
{
    // BotTester actions for specific minigames
    static class MiniGamesBotActions
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        static void Register()
        {
            BotTester.MiniGameBotActions["EggGame"] = EggBot;
            BotTester.MiniGameBotActions["BalloonsGame"] = BalloonsBot;
            BotTester.MiniGameBotActions["FastCrowdGame"] = FastCrowdBot;
        }

        static IEnumerator EggBot(BotTester bot)
        {
            var buttons = Object.FindObjectsByType<EggButton>();
            if (buttons.Length > 0)
            {
                var btn = buttons.GetRandom();
                var nClicks = buttons.Length == 1 ? 10 : 1;
                for (int i = 0; i < nClicks; i++)
                {
                    bot.Click(btn);
                    yield return new WaitForSeconds(0.2f);
                }
            }
        }

        static IEnumerator BalloonsBot(BotTester bot)
        {
            var balloons = Object.FindObjectsByType<BalloonController>();
            if (balloons.Length > 0)
            {
                var chosen = balloons.GetRandom();
                var nClicks = 1;
                for (int i = 0; i < nClicks; i++)
                {
                    chosen.TapAction();
                    yield return new WaitForSeconds(0.1f);
                }
            }
        }

        static IEnumerator FastCrowdBot(BotTester bot)
        {
            if (GlobalUI.WidgetPopupWindow.isActiveAndEnabled)
            {
                bot.Click(GlobalUI.WidgetPopupWindow.ButtonGO);
                yield return new WaitForSeconds(0.2f);
            }
            var lls = Object.FindObjectsByType<StrollingLivingLetter>();
            if (lls.Length > 0)
            {
                var ll = lls.GetRandom();
                var drops = Object.FindObjectsByType<DropAreaWidget>();
                if (drops.Length > 0)
                {
                    ll.DropOnArea(drops[0]);
                    yield return new WaitForSeconds(0.2f);
                }
            }
        }
    }
}
