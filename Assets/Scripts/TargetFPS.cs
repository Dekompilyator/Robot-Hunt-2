using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetFPS : MonoBehaviour
{
  public int fps;

  void Start()
  {
    Application.targetFrameRate = fps;
  }
}
