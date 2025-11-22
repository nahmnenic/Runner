using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace GameLevel
{
    public class LevelsGenerator : MonoBehaviour
    {
        public Transform Player;
        public Level[] LevelPrefabs;
        public Level FirstLevel;

        private List<Level> spawnedLevels = new List<Level>();

        private void Start()
        {
            spawnedLevels.Add(FirstLevel);
        }

        private void Update()
        {
            if (Player.position.x > spawnedLevels[spawnedLevels.Count - 1].End.position.x -15)
            {
                SpawnLevel();
            }
        }

        private void SpawnLevel()
        {
            Level newLevel = Instantiate(LevelPrefabs[Random.Range(0, LevelPrefabs.Length)]);
            newLevel.transform.position =
                spawnedLevels[spawnedLevels.Count - 1].End.position - newLevel.Begin.localPosition;
            spawnedLevels.Add(newLevel);

            if (spawnedLevels.Count > 3)
            {
                Destroy(spawnedLevels[0].gameObject);
                spawnedLevels.RemoveAt(0);
            }
        }
    }
}
