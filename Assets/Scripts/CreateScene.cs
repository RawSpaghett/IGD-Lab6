using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//to change colors, GetComponent<Renderer>().material.color = Color.whatever

public class CreateScene : MonoBehaviour
{
    public int numberOfTrees = 5;
    public int pyramidBase = 5;
    public GameObject tree;
    public GameObject stone;
    public GameObject celestial;
    public GameObject ground;
    //create folders for hierarchy, tree.transform.SetParent(forestContainer.transform);
    private GameObject forestFolder;
    private GameObject pyramidFolder;

    //color array for changing primitive materials
    private Color[] colors = 
        {Color.red,
        Color.yellow,
        Color.green,
        Color.blue,
        Color.magenta,
        Color.red,
        Color.yellow,
        Color.green,
        Color.blue,
        Color.magenta};

    void Start()
    {
        forestFolder  = new GameObject ("Forest");
        pyramidFolder = new GameObject ("Pyramid");
        IntializeVariables();
        CreateForest(numberOfTrees);
        CreatePyramid(pyramidBase);
        ManageCelestial();
    }

    void Update() //used for celestial object only
    {
        celestial.transform.RotateAround(Vector3.zero, Vector3.forward, 20 * Time.deltaTime); //the actual rotation logic for the celestial object, rotates around 0,0,0
    }

    public void IntializeVariables() //create ALL neccesary primitives,//https://docs.unity3d.com/6000.3/Documentation/ScriptReference/GameObject.CreatePrimitive.html
    {
        tree = GameObject.CreatePrimitive(PrimitiveType.Cylinder); //create primitive and plug in, this way we can instantiate our script-made prefab
        tree.name = "TRUETREE"; //rename
        tree.transform.SetParent(forestFolder.transform); //set to proper folder
        tree.SetActive(false); //hide template

        stone = GameObject.CreatePrimitive(PrimitiveType.Cube);
        stone.name = "TRUESTONE";
        stone.transform.SetParent(pyramidFolder.transform);
        stone.SetActive(false);

        celestial = GameObject.CreatePrimitive(PrimitiveType.Sphere); //doesnt need folder or template, 1/1
        celestial.name = "Celestial";
        
        ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.GetComponent<Renderer>().material.color = new Color(0.56f, 0.74f, 0.56f);//deep green
        ground.transform.localScale = new Vector3(4f,1f,4f); //change scale of the ground primitive, doesnt scale mesh but not a problem for this, default unity plane is 10 units so (10*4)
         
    }

    public void CreateForest(int amount) //spawn forest, https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Random.Range.html
    {
        for (int treeNumber = 0; treeNumber <= amount; treeNumber++)//loops through number of trees
        {
            var randomPosition = new Vector3(Random.Range(5f,15f),0,Random.Range(5f,15f)); //handles the random postion of the trees
            GameObject newTree = Instantiate(tree,randomPosition,Quaternion.identity); //using our template tree, instantiate
            newTree.name = ("Tree_" + (treeNumber+1)); //rename, should move to 2.3.4.5..
            newTree.transform.localScale = new Vector3(Random.Range(0.5f,5f),Random.Range(0.5f,5f),Random.Range(0.5f,5f)); //randomly scale each trees heigth width and length
            newTree.transform.SetParent(forestFolder.transform);//add this new object to the folder
            newTree.SetActive(true); //reenable from template state
            newTree.GetComponent<Renderer>().material.color = Color.green;
        }
    }

    public void CreatePyramid(int size) //spawn individual cubes next to one another to create pyramid
    {
        for (int layer = 1; layer <= size; layer++) //loop through each layer bottom to top
        {
            GameObject layerFolder = new GameObject ($"Layer_{layer}"); //create layer folder
            layerFolder.transform.SetParent(pyramidFolder.transform); //attatch layer folder to pyramid
            int layerSize = (size - layer); //managed cubes in layer

            for( int x = 0; x <= layerSize; x++) // Loop through every edge
            {
                for( int z = 0; z <= layerSize; z++) //Loop through every cube in that edge
                {
                    GameObject newStone = Instantiate(stone,new Vector3(x + (layer*0.5f),layer,z + (layer*0.5f)),Quaternion.identity); //offset to prevent "stairing"
                    
                    //Naming and hierarchy
                    newStone.transform.SetParent(layerFolder.transform); //attatch to appropriate folder
                    newStone.name = ($"Stone_{z}_Edge_{x}");
                    newStone.SetActive(true);
                    newStone.GetComponent<Renderer>().material.color = colors[layer];

                }
            }
        }
    }

    public void ManageCelestial() //move the celestial object and set orbit,https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Transform.RotateAround.html
    {
        celestial.transform.position = new Vector3(ground.transform.localScale.x * 10, 0, 0); //move to proper position just outside of the ground, uses scale times 10 to get actual visual size
        Light sun = celestial.AddComponent<Light>(); //attatch light component to celestial
        celestial.GetComponent<Renderer>().material.color = Color.yellow;

        //manage the light component directly in the script
        sun.intensity = 2f;
        sun.range = 100f;
        sun.color = Color.yellow;
        sun.type = LightType.Point;
    }
}
