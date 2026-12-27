using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Left click turns the page, right click goes back. The match starts after the last page.</summary>
public class TutorialBook : MonoBehaviour
{
    public List<GameObject> pages;
    public UnityEvent closeBook;
    [SerializeField] MainMenuController menu;

    int currentPage;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (currentPage < pages.Count - 1)
            {
                ShowPage(currentPage + 1);
            }
            else
            {
                enabled = false;
                closeBook.Invoke();
                menu.StartGame();
            }
        }
        else if (Input.GetKeyDown(KeyCode.Mouse1) && currentPage > 0)
        {
            ShowPage(currentPage - 1);
        }
    }

    void ShowPage(int index)
    {
        SoundSpawner.SpawnSound(transform.position, null, Sfx.MenuSelect, 0, 0.05f);
        currentPage = index;
        for (int i = 0; i < pages.Count; i++) pages[i].SetActive(i == index);
    }
}
