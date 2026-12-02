using UnityEngine;

namespace Lab20
{
    /// <summary>Самостійна робота: ScriptableObject як прототип "артефакту", який клонується через Instantiate.</summary>
    [CreateAssetMenu(fileName = "ArtifactData", menuName = "Lab20/Artifact Data")]
    public class ArtifactData : ScriptableObject
    {
        public string artifactName = "Sword";
        public int power = 10;
        public Color color = Color.white;
    }
}
