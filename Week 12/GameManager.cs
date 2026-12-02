using System.Collections;
using UnityEngine;
public class GameManager : MonoBehaviour
{
public PlayerHealth playerHealth;
public GameObject player;
public GameObject gameOverUI;
public GameObject tryHaderUI;
 public Animator animator;
private bool isGameOver = false;

void Start()
{
}
// Update is called once per frame
void Update()
{
GameEnd();
}
void GameEnd()
{
if (playerHealth.health <= 0 && isGameOver == false)
{
isGameOver = true;
StartCoroutine(BeforeEnd());
}
}
IEnumerator BeforeEnd()
{
playerHealth.healthText.text = "Health: 0";

animator.SetBool("death", true);
tryHaderUI.SetActive(true);

yield return new WaitForSeconds(3f);

player.SetActive(false);
tryHaderUI.SetActive(false);
tryHaderUI.SetActive(true);
yield return new WaitForSeconds(3f);
tryHaderUI.SetActive(false);
gameOverUI.SetActive(true);
}
}
