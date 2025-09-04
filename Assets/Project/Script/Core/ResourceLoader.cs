using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

namespace Core
{
    public class ResourceLoader// : MonoBehaviourSingleton<ResourceLoader>
    {
        public static ResourceRequest Load<T>(string path) where T : MonoBehaviour
        {
            var request = Resources.LoadAsync<T>(path);
            return request;
        }
    }
}