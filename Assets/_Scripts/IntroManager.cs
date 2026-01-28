using UnityEngine;
using UnityEngine.SceneManagement; // Thư viện chuyển cảnh
using UnityEngine.Video;           // Thư viện Video

public class IntroManager : MonoBehaviour
{
    public VideoPlayer mayChieu; // Ô để gắn Video Player

    void Start()
    {
        // Đăng ký: Khi video chạy đến điểm cuối -> Gọi hàm VaoGame
        mayChieu.loopPointReached += VaoGame;
    }

    // Hàm này dùng cho Nút Bấm
    public void BamNutSkip()
    {
        Debug.Log("Người chơi bấm Skip!");
        VaoGame(mayChieu); // Gọi hàm vào game ngay lập tức
    }

    // Hàm thực hiện chuyển cảnh
    void VaoGame(VideoPlayer vp)
    {
        // Load Scene tên là "Gameplay" (Bạn đã tạo file này trong thư mục Scenes rồi)
        SceneManager.LoadScene("Gameplay");
    }
}