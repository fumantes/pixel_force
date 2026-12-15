using System.Collections.Generic;
using UnityEngine;

public class CursorManager : MonoBehaviour {

    public static CursorManager Instance { get; private set; }

    [SerializeField] private List<CursorAnimation> cursorAnimationList;

    private CursorAnimation cursorAnimation;

    private int currentFrame;
    private float frameTimer;
    private int frameCount;

    public enum CursorType {
        Normal,    
        Shooting,
        Hit,
    }

    private void Awake() {
        Instance = this;
    }

    private void Start() {
        SetActiveCursorType(CursorType.Normal);
    }

    private void Update() {
        frameTimer -= Time.deltaTime;
        if (frameTimer <= 0f) {
            frameTimer += cursorAnimation.frameRate;
            currentFrame = (currentFrame + 1) % frameCount;

            if (currentFrame == 0 && cursorAnimation.cursorType != CursorType.Normal) {
                SetActiveCursorAnimation(GetCursorAnimation(CursorType.Normal));
                return;
            }

            Cursor.SetCursor(cursorAnimation.textureArray[currentFrame], cursorAnimation.offset, CursorMode.Auto);
        }
    }

    public void SetActiveCursorType(CursorType cursorType) {
        if (cursorAnimation != null && cursorType < cursorAnimation.cursorType) return;

        SetActiveCursorAnimation(GetCursorAnimation(cursorType));
    }

    private CursorAnimation GetCursorAnimation(CursorType cursorType) {
        foreach (CursorAnimation cursorAnimation in cursorAnimationList) {
            if (cursorAnimation.cursorType == cursorType) {
                return cursorAnimation;
            }
        }
        return null;
    }

    private void SetActiveCursorAnimation(CursorAnimation cursorAnimation) {
        this.cursorAnimation = cursorAnimation;
        currentFrame = 0;
        frameTimer = cursorAnimation.frameRate;
        frameCount = cursorAnimation.textureArray.Length;

        Cursor.SetCursor(cursorAnimation.textureArray[0], cursorAnimation.offset, CursorMode.Auto);
    }

    [System.Serializable]
    public class CursorAnimation {
        public CursorType cursorType;
        public Texture2D[] textureArray;
        public float frameRate;
        public Vector2 offset;
    }
}