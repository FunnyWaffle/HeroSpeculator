using Unity.AI.Navigation;
using UnityEngine;

namespace Assets.Scripts.SpawnZones
{
    public class SafeZoneSpawnZone : SpawnZone<SaveZone>
    {
        [SerializeField] private NavMeshSurface[] _surfaces;

        private int _appearedZoneCount;

        protected override void InitializeObject(SaveZone zone)
        {
            zone.Appeared += OnZoneAppeared;
            zone.Initialize();
        }

        public bool IsSaved(HitBox hitBox)
        {
            foreach (var zone in Objects)
            {
                if (zone.IsSaved(hitBox))
                    return true;
            }

            return false;
        }

        public void DisableZones()
        {
            foreach (var zone in Objects)
            {
                zone.Despawn();
            }
        }

        private void OnZoneAppeared()
        {
            _appearedZoneCount++;

            if (_appearedZoneCount == Objects.Count)
                RebakeSurfaces();
        }

        private void RebakeSurfaces()
        {
            foreach (var surface in _surfaces)
            {
                surface.RemoveData();
                surface.BuildNavMesh();
            }
        }
    }
}
