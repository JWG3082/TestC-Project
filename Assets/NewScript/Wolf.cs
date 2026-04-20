using UnityEngine;

public class Wolf : BaseObject, IBaseObject 
{
   public void Move()
   {
      Debug.Log("Wolf Move");
   }
   
   public override void FastMove()
   {
      Debug.Log("Wolf Fast Move");
   }
}
