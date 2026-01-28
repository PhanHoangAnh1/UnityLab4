using UnityEngine;
using UnityEngine.Video; // <-- BẮT BUỘC PHẢI CÓ DÒNG NÀY

public class Lab5_VideoControl : MonoBehaviour
{
    private VideoPlayer mayChieu;

    void Start()
    {
        // Lấy component VideoPlayer gắn trên cùng vật thể
        mayChieu = GetComponent<VideoPlayer>();
    }

    void Update()
    {
        // Nếu nhấn phím V
        if (Input.GetKeyDown(KeyCode.V))
        {
            // Nếu video chưa chạy thì Play, đang chạy thì thôi
            if (!mayChieu.isPlaying)
            {
                mayChieu.Play();
                Debug.Log("Đang chiếu phim...");
            }
        }
    }
}