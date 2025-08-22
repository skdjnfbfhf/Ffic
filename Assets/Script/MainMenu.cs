using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{

    //2
    [Header("UI Panels")]
    public GameObject mainMenuPanel;   // 메인 메뉴 패널


    // 게임 시작 버튼 눌렀을 때
    public void OnStartGameClicked()
    {
        Debug.Log("게임 시작 버튼 클릭됨!");
        SceneManager.LoadScene(1); // 게임 씬으로 이동
    }

    // 설명 보기 버튼 눌렀을 때


    public void OnExitGameClicked()
    {
        Debug.Log("게임 종료 버튼 클릭됨!");
        Application.Quit(); // 게임 종료
    }
}