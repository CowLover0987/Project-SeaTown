using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ChapterData", menuName = "Scriptable Objects/ChapterData")]
public class ChapterData : ScriptableObject
{
    public string chapterName;
    public List<DeliveryObject> deliveries;
}
