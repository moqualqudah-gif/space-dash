using UnityEngine;

public class MuteControl : MonoBehaviour
{

   public void mute()
   {
      AudioListener.volume=0;
    
   }
    public void unmute()
   {
      AudioListener.volume=1;
   }
    
}
