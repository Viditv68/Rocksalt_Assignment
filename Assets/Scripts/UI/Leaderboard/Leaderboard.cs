using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

public class Leaderboard : NetworkBehaviour
{
    [SerializeField] private Transform leaderboardEntityHolder;
    [SerializeField] private LeaderboardEntity leaderboardEntity;

    private NetworkList<LeaderboardEntityState> leaderboardEntities;
    private List<LeaderboardEntity> leaderboardEntitiesList = new List<LeaderboardEntity>();

    private void Awake()
    {
        leaderboardEntities = new NetworkList<LeaderboardEntityState>();
    }

    public override void OnNetworkSpawn()
    { 
        if (IsClient)
        {
            leaderboardEntities.OnListChanged += HandleLeaderboardEntitiesChanged;
            foreach (LeaderboardEntityState entity in leaderboardEntities)
            {
                HandleLeaderboardEntitiesChanged(new NetworkListEvent<LeaderboardEntityState>
                {
                    Type = NetworkListEvent<LeaderboardEntityState>.EventType.Add,
                    Value = entity
                });
                
            }
        }
        if (IsServer)
        {
            PlayerTank[] players = FindObjectsByType<PlayerTank>(FindObjectsSortMode.None);
            foreach (PlayerTank player in players)
            {
                HandlePlayerSpawned(player);
            }

            PlayerTank.OnPlayerSpawned += HandlePlayerSpawned;
            PlayerTank.OnPlayerDespawned += HandlePlayerDespawned;

        }
    }

    public override void OnNetworkDespawn()
    {
        if (IsClient)
        {
            leaderboardEntities.OnListChanged -= HandleLeaderboardEntitiesChanged;
        }
        if (IsServer)
        {
            PlayerTank.OnPlayerSpawned -= HandlePlayerSpawned;
            PlayerTank.OnPlayerDespawned -= HandlePlayerDespawned;
        }
    }

    private void HandlePlayerSpawned(PlayerTank player)
    {
        leaderboardEntities.Add(new LeaderboardEntityState{
            ClientId = player.OwnerClientId,
            PlayerName = player.playerName.Value,
            Score = 0
            });
        
    }

    private void HandlePlayerDespawned(PlayerTank player)
    {
        if (leaderboardEntities == null)
        {
            return;
        }
        foreach (LeaderboardEntityState entity in leaderboardEntities)
        {
            if (entity.ClientId != player.OwnerClientId)
            {
                continue;
            }

            leaderboardEntities.Remove(entity);
        }
        
    }
    
    private void HandleLeaderboardEntitiesChanged(NetworkListEvent<LeaderboardEntityState> changeEvent)
    {
        switch (changeEvent.Type)
        {
            case NetworkListEvent<LeaderboardEntityState>.EventType.Add:
                if (!leaderboardEntitiesList.Any(x => x.ClientId == changeEvent.Value.ClientId))
                {
                    LeaderboardEntity entity = Instantiate(leaderboardEntity, leaderboardEntityHolder);
                    leaderboardEntity.Initialize(changeEvent.Value.ClientId, changeEvent.Value.PlayerName, changeEvent.Value.Score);
                    leaderboardEntitiesList.Add(leaderboardEntity);
                }
                break;
            case NetworkListEvent<LeaderboardEntityState>.EventType.Remove:
                LeaderboardEntity entityToRemove =
                    leaderboardEntitiesList.FirstOrDefault(x => x.ClientId == changeEvent.Value.ClientId);
                if (entityToRemove != null)
                {
                    entityToRemove.transform.SetParent(null);
                    Destroy(entityToRemove.gameObject);
                    leaderboardEntitiesList.Remove(entityToRemove);
                }
                break;
            case NetworkListEvent<LeaderboardEntityState>.EventType.Value:
                LeaderboardEntity entityToUpdate =
                    leaderboardEntitiesList.FirstOrDefault(x => x.ClientId == changeEvent.Value.ClientId);
                if (entityToUpdate != null)
                {
                    entityToUpdate.UpdateScore(changeEvent.Value.Score);
                }

                break;
        }
    }

}
