using UnityEngine;

public class Lab1_AudioControl : MonoBehaviour
{
    private AudioSource caiLoa;

    // Biến này tạo ra một ô trống để bạn kéo file nhạc vào
    public AudioClip fileAmThanh; 

    void Start()
    {
        // Tự động tìm cái loa gắn trên vật thể
        caiLoa = GetComponent<AudioSource>();
        
        // Gán file nhạc vào loa (Fix lỗi không hiện ô AudioClip trong Inspector)
        caiLoa.clip = fileAmThanh;
    }

    void Update()
    {
        // Nhấn Space để Bật
        if (Input.GetKeyDown(KeyCode.Space))
        {
            caiLoa.Play();
            Debug.Log("Đang phát nhạc!");
        }

        // Nhấn S để Tắt
        if (Input.GetKeyDown(KeyCode.S))
        {
            caiLoa.Stop();
            Debug.Log("Đã dừng nhạc!");
        }
    }
}