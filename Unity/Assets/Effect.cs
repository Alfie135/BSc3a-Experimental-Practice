using UnityEngine;
using UnityEngine.VFX;

public class BurningObject : MonoBehaviour
{
    [SerializeField]
    private Material burningMaterial;

    [SerializeField]
    private VisualEffect burningVisualEffect; //Variable of our visual effect
    private float burningCounter = 0;
    bool activated = false; 

    void Start()
    {
        //Ensure the burning effect is off at the start
        burningMaterial.SetFloat("_Burning", 0);
        burningVisualEffect.SetBool("Enable", false);
        burningVisualEffect.SetBool("EnableSmoke", false);
        burningVisualEffect.SetBool("EnableSpaceEffect", false);
    }
    void Update()
    {
        //Gets user input and then toggles between activated true and false.
        if (Input.GetKeyDown(KeyCode.Space))
        {
            activated = !activated;
        }

        //When activated and burning is below 1 add deltaTime to the burning counter
        if (activated && burningMaterial.GetFloat("_Burning") < 1)
        {
            burningMaterial.SetFloat("_Burning", Mathf.Clamp((burningCounter += Time.deltaTime), 0, 1));
            Debug.Log("BurningTurningOn");
        }

        else if (!activated && burningMaterial.GetFloat("_Burning") > 0)
        {
            burningMaterial.SetFloat("_Burning", Mathf.Clamp((burningCounter -= Time.deltaTime), 0, 1));
            Debug.Log("BurningTurningOff");
        }
        
        //If Material is burning, enable particles
        if (burningMaterial.GetFloat("_Burning") >=1)
        {
            burningVisualEffect.SetBool("Enable", true);
            burningVisualEffect.SetBool("EnableSmoke", true);
        }
        else //Otherwise disable
        {
            burningVisualEffect.SetBool("Enable", false);
            burningVisualEffect.SetBool("EnableSmoke", false);
        }

        //////////////////

        if (Input.GetKeyDown(KeyCode.S))
        {
            burningVisualEffect.SetBool("EnableSpaceEffect", !burningVisualEffect.GetBool("EnableSpaceEffect"));
        }

        if (activated && burningMaterial.GetFloat("_Burning") < 1)
        {
            burningMaterial.SetFloat("_Burning", Mathf.Clamp((burningCounter += Time.deltaTime), 0, 1));
            Debug.Log("SpaceTurningOn");
        }

        else if (!activated && burningMaterial.GetFloat("_Burning") > 0)
        {
            burningMaterial.SetFloat("_Burning", Mathf.Clamp((burningCounter -= Time.deltaTime), 0, 1));
            Debug.Log("SpaceTurningOff");
        }






    }
}
