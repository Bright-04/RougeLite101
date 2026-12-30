using UnityEngine;
using UnityEngine.UI;

/// <summary>A small bar above an enemy that was hit. It goes away when the fight moves on.</summary>
public class EnemyHealthBar : MonoBehaviour
{
    private const float VisibleTime = 3f;

    [SerializeField] private Image fill;

    private float timeLeft;

    public EnemyHealth Enemy { get; private set; }

    public void Show(EnemyHealth enemy)
    {
        Enemy = enemy;
        timeLeft = VisibleTime;
        fill.fillAmount = (float)enemy.CurrentHealth / enemy.MaxHealth;
        gameObject.SetActive(true);
        LateUpdate();
    }

    private void LateUpdate()
    {
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f || Enemy == null || Enemy.IsDead || Camera.main == null)
        {
            Enemy = null;
            gameObject.SetActive(false);
            return;
        }

        transform.position = (Vector2)Camera.main.WorldToScreenPoint(Enemy.HeadPosition);
    }
}
