using System;
using UnityEngine;

[Serializable]
public class ForestInspectableItem
{
    public string id;
    public string displayName;
    public string category;
    public string subtitle;
    [TextArea(2, 5)] public string description;
    [TextArea(2, 4)] public string ecologicalRole;
    [TextArea(2, 4)] public string karhutlaImpact;

    [Tooltip("Posisi & ukuran hotspot relatif terhadap Background (0..1, origin kiri-bawah).")]
    public Rect normalizedRect = new Rect(0.45f, 0.45f, 0.1f, 0.1f);
}

[Serializable]
public class ForestQuizQuestion
{
    public string quizId;
    [TextArea(2, 5)] public string question;
    public string[] options = new string[4];
    [Range(0, 3)] public int correctIndex;
    [TextArea(2, 5)] public string explanation;
}
