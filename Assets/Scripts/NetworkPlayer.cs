using System.Diagnostics;
using Unity.Netcode;
using UnityEngine;



public partial class NetworkPlayer : NetworkBehaviour
{
    private ulong myClientID;
    private NetworkVariable<int> winCount = new();
    [SerializeField] private GameObject alPrefab;
    [SerializeField] private Rigidbody2D alRigid;
    private void Awake()
    {
        // 값이 바뀔 때 동기화를 위해 프로퍼티로 선언되어있음.
        winCount.Value = 0;
        // 바뀌기 전과 후를 돌려줌
        winCount.OnValueChanged += (prev, cur) => { };
    }

    // 네트워크의 Spawn()메서드 호출시 실행.
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        myClientID = NetworkObject.OwnerClientId;

        if (IsOwner)
        {
            UnityEngine.Debug.Log($"내 소유 오브젝트 생성 {gameObject}");
        }

        // 네트워크와 연결 해제 시 대상 오브젝트 삭제 -> 호스트 또는 서버에서 가능.
        if (IsServer)
        {
            NetworkManager.Singleton.OnClientDisconnectCallback -= DespawnOnDisconnect;
            NetworkManager.Singleton.OnClientDisconnectCallback += DespawnOnDisconnect;
            GameObject inst = Instantiate(alPrefab);
            if (inst?.TryGetComponent(out NetworkObject asNetworkObject) ?? false)
            {
                alRigid = inst.GetComponent<Rigidbody2D>();

                // 만들어진 네트워크 오브젝트를 생성
                asNetworkObject.Spawn(true);
                // 오브젝트의 주인 정해주기
                asNetworkObject.ChangeOwnership(myClientID);

                // 오브젝트의 owner가 서버에서 나가더라도 오브젝트 유지
                asNetworkObject.DontDestroyWithOwner = false;
            }
        }
    }
    private void Update()
    {
        if (IsOwner)
        {
            if (Input.GetKey(KeyCode.DownArrow)) ShootingRpc(Vector2.down);
            if (Input.GetKey(KeyCode.UpArrow)) ShootingRpc(Vector2.up);
            if (Input.GetKey(KeyCode.LeftArrow)) ShootingRpc(Vector2.left);
            if (Input.GetKey(KeyCode.RightArrow)) ShootingRpc(Vector2.right);
        }
    }
    // 네트워크 함수는 어느 객체에서 연산을 수행하는지가 매우 중요함.
    // Remote Procedure Call : 다른 컴퓨터에서 프로시저를 원격으로 실행
    // 클라이언트가 요청 시 서버에서 실행시켜줌.
    [Rpc(SendTo.Server)]
    public void ShootingRpc(Vector2 direction)
    {
        if (alRigid is not null)
        {
            alRigid.AddForce(direction);
        }
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        if (IsServer)
        {
            NetworkManager.Singleton.OnClientDisconnectCallback -= DespawnOnDisconnect;
        }
    }

    public void DespawnOnDisconnect(ulong clientID)
    {
        if (clientID == myClientID)
        {
            UnityEngine.Debug.Log(clientID);
            NetworkObject.Despawn(true);
        }
    }
}
