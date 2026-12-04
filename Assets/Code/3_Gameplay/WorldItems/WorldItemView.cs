using System.Threading;
using Code.Gameplay.InventorySystem.Model;
using Code.Gameplay.Player.View;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Code.Gameplay.WorldItems
{
    public sealed class WorldItemView : MonoBehaviour
    {
        private static readonly Color NormalColor = new(1f, 1f, 1f, 0.5f);
        private static readonly Color HighlightedColor = Color.white;
        private static readonly Color FlashColor = Color.red;
        private const int FlashCount = 3;
        private const float FlashDuration = 0.15f;

        [SerializeField] private SpriteRenderer _renderer;

        public ItemId Id { get; private set; }
        public bool IsPlayerInRange { get; private set; }

        private CancellationTokenSource _flashCts;

        public void Init(ItemConfig config)
        {
            Id = config.Id;
            _renderer.sprite = config.WorldSprite;
            ApplyStateColor();
        }

        public void FlashRed()
        {
            _flashCts?.Cancel();
            _flashCts?.Dispose();
            _flashCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);

            FlashAsync(_flashCts.Token).Forget();
        }

        private void OnDestroy()
        {
            _flashCts?.Cancel();
            _flashCts?.Dispose();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerFacade>() == null) return;

            IsPlayerInRange = true;
            ApplyStateColor();
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<PlayerFacade>() == null) return;

            IsPlayerInRange = false;
            ApplyStateColor();
        }

        private void ApplyStateColor()
        {
            _renderer.color = IsPlayerInRange ? HighlightedColor : NormalColor;
        }

        private async UniTaskVoid FlashAsync(CancellationToken ct)
        {
            for (int i = 0; i < FlashCount; i++)
            {
                bool canceled = await _renderer.DOColor(FlashColor, FlashDuration)
                                               .SetLink(gameObject)
                                               .ToUniTask(cancellationToken: ct)
                                               .SuppressCancellationThrow();
                if (canceled) return;

                ApplyStateColor();

                canceled = await UniTask.Delay(
                        System.TimeSpan.FromSeconds(FlashDuration),
                        cancellationToken: ct)
                    .SuppressCancellationThrow();
                if (canceled) return;
            }
        }
    }
}
