using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridSquare : MonoBehaviour
{
    public Image hooverImage;
    public Image activeImage;
    public Image normalImage;
    public List<Sprite> normalImages;

    private Config.SquareColor currentSquareColor_ = Config.SquareColor.NotSet;
    private Coroutine _bounceRoutine;
    private static readonly Vector3 BounceStartScale = new Vector3(0.7f, 0.7f, 1f);
    private static readonly Vector3 BouncePeakScale = new Vector3(1.12f, 1.12f, 1f);
    private const float BounceUpDuration = 0.09f;
    private const float BounceDownDuration = 0.09f;

    public Config.SquareColor GetCurrentColor()
    {
        return currentSquareColor_;
    }

    public bool Selected { get; set; }
    public int SquareIndex { get; set; }
    public bool SquareOccupied { get; set; }

    void Start()
    {
        Selected = false;
        SquareOccupied = false;
    }
    public bool CanWeUseThisSquare()
    {
        return hooverImage.gameObject.activeSelf;
    }

    public void PlaceShapeOnBoard(Config.SquareColor color)
    {
        currentSquareColor_ = color;
        ActivateSquare();
    }

    public void ActivateSquare()
    {
        hooverImage.gameObject.SetActive(false);
        activeImage.gameObject.SetActive(true);
        Selected = true;
        SquareOccupied = true;

        if (_bounceRoutine != null)
        {
            StopCoroutine(_bounceRoutine);
        }
        _bounceRoutine = StartCoroutine(BounceActiveImage());
    }

    public void Deactivate()
    {
        if (_bounceRoutine != null)
        {
            StopCoroutine(_bounceRoutine);
            _bounceRoutine = null;
        }
        activeImage.transform.localScale = Vector3.one;
        currentSquareColor_ = Config.SquareColor.NotSet;
        activeImage.gameObject.SetActive(false);
    }

    private IEnumerator BounceActiveImage()
    {
        Transform t = activeImage.transform;
        float elapsed = 0f;

        while (elapsed < BounceUpDuration)
        {
            elapsed += Time.deltaTime;
            float p = Mathf.Clamp01(elapsed / BounceUpDuration);
            float eased = 1f - (1f - p) * (1f - p);
            t.localScale = Vector3.LerpUnclamped(BounceStartScale, BouncePeakScale, eased);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < BounceDownDuration)
        {
            elapsed += Time.deltaTime;
            float p = Mathf.Clamp01(elapsed / BounceDownDuration);
            float eased = 1f - (1f - p) * (1f - p);
            t.localScale = Vector3.LerpUnclamped(BouncePeakScale, Vector3.one, eased);
            yield return null;
        }

        t.localScale = Vector3.one;
        _bounceRoutine = null;
    }

    public void ClearOccupied()
    {
        currentSquareColor_ = Config.SquareColor.NotSet;
        Selected = false;
        SquareOccupied = false;
    }

    public void SetImage(bool setFirstImage)
    {
        normalImage.GetComponent<Image>().sprite = setFirstImage ? normalImages[1] : normalImages[0];
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (SquareOccupied == false)
        {
            Selected = true;
            hooverImage.gameObject.SetActive(true);
        }
        else if (collision.GetComponent<ShapeSquare>() != null)
        {
            collision.GetComponent<ShapeSquare>().SetOccupied();
        }

    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (SquareOccupied == false)
        {
            Selected = true;
            hooverImage.gameObject.SetActive(true);
        }
        else if (collision.GetComponent<ShapeSquare>() != null)
        {
            collision.GetComponent<ShapeSquare>().SetOccupied();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (SquareOccupied == false)
        {
            Selected = false;
            hooverImage.gameObject.SetActive(false);
        }
        else if (collision.GetComponent<ShapeSquare>() != null)
        {
            collision.GetComponent<ShapeSquare>().UnSetOccupied();
        }
    }

}
