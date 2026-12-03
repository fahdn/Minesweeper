using Minesweeper.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace Minesweeper {
    internal class SoundManager {
        SoundPlayer player;
        public SoundManager() {
            player = new SoundPlayer();
            player.Stream = Resources.bomb_sfx;
            player.Play(); // Loads the file
            player.Stream = Resources.flag_sfx;
            player.Load(); // Loads the file

        }
        public enum enSoundEffects { Bomb, Flag}
        public void Play(enSoundEffects effect) {
            switch (effect) {
                case enSoundEffects.Bomb:
                    player.Stream = Resources.bomb_sfx;
                    player.Play(); // Or use PlayLooping() / PlaySync()
                    break;
                case enSoundEffects.Flag:
                    player.Stream = Resources.flag_sfx;
                    player.Play(); // Or use PlayLooping() / PlaySync()
                    break;
            }
        }
    }
}
