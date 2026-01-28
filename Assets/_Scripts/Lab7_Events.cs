using UnityEngine;
using UnityEngine.Video; 

public class Lab7_Events : MonoBehaviour
{
    // Tạo ô trống để lát kéo cái máy chiếu vào
    public VideoPlayer mayChieu;

    void Start()
    {
        // Đăng ký sự kiện: "Nếu chạy đến điểm lặp (hết video) thì gọi hàm HetVideo"
        mayChieu.loopPointReached += HetVideo;
    }

    // Hàm này sẽ tự động chạy khi video kết thúc
    void HetVideo(VideoPlayer vp)
    {
        Debug.Log("Video đã chạy xong! Chuyển cảnh thôi!");
        // Sau này ta sẽ viết code chuyển màn chơi ở đây
    }
}