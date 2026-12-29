using UnityEngine;

[CreateAssetMenu(fileName = "Skill Data", menuName = "Scriptable Objects/Skill Data")]
public class SkillDataSO : ScriptableObject 
{
        [SerializeField] private Transform skillPrefab;

        public Transform SkillPrefab => skillPrefab;
}

  

