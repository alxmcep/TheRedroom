using System;
using System.Collections.Generic;
using UnityEngine;

public class RedroomGameState : MonoBehaviour
{
    [Serializable]
    public class Objective
    {
        [SerializeField] private string _text;
        [SerializeField] private string _completionFlag;
        [SerializeField] private string _requiredFlag;

        public string Text => _text;
        public string CompletionFlag => _completionFlag;
        public string RequiredFlag => _requiredFlag;

        public Objective(string text, string completionFlag, string requiredFlag)
        {
            _text = text;
            _completionFlag = completionFlag;
            _requiredFlag = requiredFlag;
        }
    }

    [Serializable]
    public class FlagNote
    {
        [SerializeField] private string _flag;
        [SerializeField, TextArea(2, 5)] private string _note;

        public string Flag => _flag;
        public string Note => _note;
    }

    public static RedroomGameState Instance { get; private set; }
    public event Action Changed;

    [Header("Day 1 Objectives (in story order)")]
    [Tooltip("Required Flag controls when an objective becomes visible. An empty Required Flag means no prerequisite.")]
    [SerializeField] private List<Objective> _objectives = new List<Objective>
    {
        new Objective("Follow Addi to your desk using WASD.", "reached_desk", "met_addi"),
        new Objective("Meet your new boss in his office.", "met_boss", "tools_tutorial_complete"),
        new Objective("Collect evidence using your camera.", "photo_car_taken", "assignment_accepted"),
        new Objective("Write article using evidence.", "article_submitted", "returned_to_office"),
        new Objective("Meet with boss.", "boss_review_complete", "article_submitted"),
        new Objective("Head home.", "day1_complete", "boss_review_complete")
    };

    [Header("Notes Added Automatically by Flags")]
    [Tooltip("Each entry connects a flag name to a note. Notes are added when that flag becomes true.")]
    [SerializeField] private List<FlagNote> _flagNotes = new List<FlagNote>();

    private readonly HashSet<string> _flags = new HashSet<string>(StringComparer.Ordinal);
    private readonly List<string> _notes = new List<string>();

    public IReadOnlyList<string> Notes => _notes.AsReadOnly();
    public IReadOnlyList<Objective> Objectives => _objectives.AsReadOnly();

    public string CurrentObjectiveText
    {
        get
        {
            foreach (Objective objective in _objectives)
            {
                if (objective == null || HasFlag(objective.CompletionFlag))
                {
                    continue;
                }

                // Do not skip ahead to a later objective while the first
                // unfinished objective is waiting for its story prerequisite.
                if (!string.IsNullOrWhiteSpace(objective.RequiredFlag) &&
                    !HasFlag(objective.RequiredFlag))
                {
                    return string.Empty;
                }

                return objective.Text;
            }

            return string.Empty;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // Only the extra copy of this new state object is removed.
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // This component belongs on its own root-level GameObject.
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public bool HasFlag(string flag)
    {
        return !string.IsNullOrWhiteSpace(flag) && _flags.Contains(flag);
    }

    // The one-argument method can also be connected to Inspector UnityEvents.
    public void SetFlag(string flag)
    {
        SetFlagValue(flag, true);
    }

    public void SetFlagValue(string flag, bool value)
    {
        if (string.IsNullOrWhiteSpace(flag))
        {
            Debug.LogWarning("A story flag must have a name.", this);
            return;
        }

        bool changed = value ? _flags.Add(flag) : _flags.Remove(flag);
        if (!changed)
        {
            return;
        }

        if (value)
        {
            foreach (FlagNote rule in _flagNotes)
            {
                if (rule != null && rule.Flag == flag)
                {
                    AddNoteWithoutNotification(rule.Note);
                }
            }
        }

        // Notify once, after both the flag and its notes are ready.
        Changed?.Invoke();
    }

    public void AddNote(string text)
    {
        if (AddNoteWithoutNotification(text))
        {
            Changed?.Invoke();
        }
    }

    private bool AddNoteWithoutNotification(string text)
    {
        if (string.IsNullOrWhiteSpace(text) || _notes.Contains(text))
        {
            return false;
        }

        _notes.Add(text);
        return true;
    }
}
