using UnityEngine;

public class Lab3_GlobalControl : MonoBehaviour
{
    void Update()
    {
        // --- CHỨC NĂNG 1: MUTE (Phím M) ---
        if (Input.GetKeyDown(KeyCode.M))
        {
            // Kiểm tra: Nếu volume đang to (>0) thì gán về 0 (Tắt tiếng)
            // Ngược lại thì gán về 1 (Bật tiếng lại)
            if (AudioListener.volume > 0)
            {
                AudioListener.volume = 0;
                Debug.Log("Đã tắt tiếng toàn bộ (Muted)");
            }
            else
            {
                AudioListener.volume = 1;
                Debug.Log("Đã bật tiếng (Unmuted)");
            }
        }

        // --- CHỨC NĂNG 2: PAUSE AUDIO (Phím P) ---
        if (Input.GetKeyDown(KeyCode.P))
        {
            // Đảo ngược trạng thái Pause hiện tại
            // Nếu đang Pause -> Bỏ Pause. Nếu đang chạy -> Pause.
            AudioListener.pause = !AudioListener.pause;
            
            Debug.Log("Trạng thái Pause Audio: " + AudioListener.pause);
        }
    }
}