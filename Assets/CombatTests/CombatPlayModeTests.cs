using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class CombatPlayModeTests
{
    private GameObject hero;
    private PolygonCollider2D first;
    private PolygonCollider2D second;

    [UnitySetUp]
    public IEnumerator LoadArena()
    {
        Time.timeScale = 1;
        yield return SceneManager.LoadSceneAsync("Levels");
        yield return null;
        hero = GameObject.FindGameObjectWithTag("Player");
        first = hero.transform.Find("Attack1").GetComponent<PolygonCollider2D>();
        second = hero.transform.Find("Attack2").GetComponent<PolygonCollider2D>();
        Assert.IsFalse(first.enabled || second.enabled);
    }

    [TearDown]
    public void RestoreClock() => Time.timeScale = 1;

    [UnityTest]
    public IEnumerator BufferedPressUsesBothSwordWindowsInOrder()
    {
        hero.SendMessage("RegisterAttackInput");
        hero.SendMessage("RegisterAttackInput");

        bool sawFirst = false, sawSecond = false;
        float deadline = Time.time + 1.15f;
        while (Time.time < deadline)
        {
            Assert.IsFalse(first.enabled && second.enabled);
            if (first.enabled)
            {
                Assert.IsFalse(sawSecond);
                sawFirst = true;
            }
            if (second.enabled)
            {
                Assert.IsTrue(sawFirst);
                sawSecond = true;
            }
            yield return null;
        }
        Assert.IsTrue(sawFirst && sawSecond);
        Assert.IsFalse(first.enabled || second.enabled);
    }

    [UnityTest]
    public IEnumerator FirstWaveGoblinTakesOneThenTwoDamage()
    {
        hero.GetComponent<Rigidbody2D>().position = new Vector2(0, -2.94f);
        hero.GetComponent<SpriteRenderer>().flipX = false;
        float deadline = Time.time + 2;
        GameObject goblin;
        while (!(goblin = GameObject.FindGameObjectWithTag("Enemy")) && Time.time < deadline)
            yield return null;
        Assert.IsNotNull(goblin);
        goblin.GetComponent<Rigidbody2D>().position = new Vector2(1.2f, -3.09f);

        // Runtime scripts are in Assembly-CSharp, outside this test assembly.
        Component health = goblin.GetComponent("EnemyHealthSystem");
        var hp = health.GetType().GetProperty("CurrentHealth");
        Assert.AreEqual(6, hp.GetValue(health));
        hero.SendMessage("RegisterAttackInput");
        hero.SendMessage("RegisterAttackInput");
        yield return new WaitForSeconds(1.05f);
        Assert.AreEqual(3, hp.GetValue(health));
        Assert.IsFalse(first.enabled || second.enabled);
    }

    [UnityTest]
    public IEnumerator DeathDuringSwingKeepsResultsOpenAndStopsInput()
    {
        hero.SendMessage("RegisterAttackInput");
        yield return new WaitForSeconds(0.3f);
        hero.SendMessage("Kill");
        yield return null;
        Assert.AreEqual("Levels", SceneManager.GetActiveScene().name);
        Assert.AreEqual(0f, Time.timeScale);
        Assert.IsNotNull(GameObject.Find("RetryButton"));
        Assert.IsFalse(first.enabled || second.enabled);
    }
}
