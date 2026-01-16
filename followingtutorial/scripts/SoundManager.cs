using Godot;
using System;

public enum BusName {
    Music,
	SFX,
    AdditionalMusic,
}


public partial class SoundManager : Node {
	
	public static void MuteBus(BusName busName) {
        int busIndex = AudioServer.GetBusIndex(busName.ToString());
        AudioServer.SetBusVolumeLinear(busIndex, 0f);
    } 

	public static void SoundBus(BusName busName) {
        int busIndex = AudioServer.GetBusIndex(busName.ToString());
        AudioServer.SetBusVolumeLinear(busIndex, 1f);
    }


}
