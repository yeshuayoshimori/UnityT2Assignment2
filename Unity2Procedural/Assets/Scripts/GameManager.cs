using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    [Header("Goal: feed the herd before time runs out")]
    [SerializeField] private int mealsToWin = 8;
    [SerializeField] private float timeLimit = 90f;
 
    [Header("Events (HUD listens to them)")] //announcing changes UnityEvent
    public UnityEvent<int> onMealsChanged;
    public UnityEvent<int> onTimeChanged;
    public UnityEvent<int> onCreaturesChanged;
    public UnityEvent<string> onGameEnded;
 
    public int MealsToWin => mealsToWin;
 
    private int meals;
    private int alive;
    private float timeLeft;
    private int shownSeconds = -1;
    private bool started;// timer starts when a creature is spawned
    private bool ended;
 
    void Start()
    {
        timeLeft = timeLimit;
        onMealsChanged.Invoke(meals);
        onTimeChanged.Invoke(Mathf.CeilToInt(timeLeft));
        onCreaturesChanged.Invoke(alive);
    }
 
    void Update()
    {
        //R restarts at any moment
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }
 
        if (!started || ended) return;
 
        timeLeft -= Time.deltaTime;
        int seconds = Mathf.CeilToInt(Mathf.Max(timeLeft, 0f));
        if (seconds != shownSeconds) // only tell when the number changes
        {
            shownSeconds = seconds;
            onTimeChanged.Invoke(seconds);
        }
 
        if (timeLeft <= 0f) End("You lose! Time is up.");
    }
 
    public void RegisterCreature(Creature creature)
    {
        started = true;
        alive++;
        onCreaturesChanged.Invoke(alive);
 
        creature.OnEat.AddListener(HandleEat);
        creature.OnDied.AddListener(HandleDied);
    }
 
    void HandleEat()
    {
        if (ended) return;
        meals++;
        onMealsChanged.Invoke(meals);
        if (meals >= mealsToWin) End("Herd is fed!");
    }
 
    void HandleDied()
    {
        alive--;
        onCreaturesChanged.Invoke(alive);
        if (!ended && alive <= 0) End("The herd starved to death!");
    }
 
    void End(string message)
    {
        ended = true;
        onGameEnded.Invoke(message);
    }
}