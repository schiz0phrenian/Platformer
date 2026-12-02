using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public Player player;
    public Enemy currentEnemy;
    public GameManager gameManager;
  
    private bool battleActive;
    public void StartBattle(Player p, Enemy e)
    {
        player = p;
        currentEnemy = e;

        player.playerTurn = 0f;
        currentEnemy.enemyTurn = 0f;

        battleActive = true;
        StartCoroutine(BattleLoop());
    }

    private IEnumerator BattleLoop()
    {
        yield return new WaitForSeconds(1f);
        
        while (battleActive)
        {
            if (player.currentHp <= 0 || currentEnemy.currentHp <= 0)
                break;  
            //накопление шкалы
            bool playerReady = TurnGauge.TryAdvance(ref player.playerTurn, player.speed, Time.deltaTime);
            bool enemyReady = TurnGauge.TryAdvance(ref currentEnemy.enemyTurn, currentEnemy.speed, Time.deltaTime);

            if (playerReady)
                player.OnAttackEnemy(currentEnemy);

            if (enemyReady)
                currentEnemy.OnAttackPlayer(player);

            yield return null;
        }

        battleActive = false;
        
        if(player.currentHp > 0)
        {
            Debug.Log("Win");
            gameManager.OpenMain();
        }

        else
        {
            Debug.Log("Lose");
            gameManager.OpenMain();
        }
    }

    
}
