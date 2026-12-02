using UnityEngine;

namespace Lab14
{
    /// <summary>Керування "гравцем" (капсулою) стрілками, щоб перевірити переходи FSM ворога.</summary>
    public class SimplePlayerMove : MonoBehaviour
    {
        void Update()
        {
            var dir = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            transform.position += dir * 5f * Time.deltaTime;
        }
    }
}
