using System;
using ScriptableObjects.Natural_Elements;
using Scripts.Natural_Element;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Scripts
{
    [CustomEditor(typeof(NaturalElement))]
    public class NaturalElementEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            NaturalElement naturalElement = (NaturalElement)target;

            switch (naturalElement.Type)
            {
                case NaturalElementType.Tree:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("🌳 Tree Settings", EditorStyles.boldLabel);
                    // Display and edit the TileBase array
                    EditorGUILayout.LabelField("Sprite Tree");
                    if (naturalElement.treeSprite != null)
                    {
                        for (int i = 0; i < naturalElement.treeSprite.Length; i++)
                        {
                            naturalElement.treeSprite[i] = (TileBase)EditorGUILayout.ObjectField($"Element {i}",
                                naturalElement.treeSprite[i], typeof(TileBase), false);
                        }
                    }

                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref naturalElement.treeSprite, naturalElement.treeSprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (naturalElement.treeSprite.Length > 0)
                        {
                            Array.Resize(ref naturalElement.treeSprite, naturalElement.treeSprite.Length - 1);
                        }
                    }

                    break;

                case NaturalElementType.Rock:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("🪨 Rock Settings", EditorStyles.boldLabel);
                    // Display and edit the TileBase array
                    EditorGUILayout.LabelField("Sprite Rock");
                    if (naturalElement.rockSprite != null)
                    {
                        for (int i = 0; i < naturalElement.rockSprite.Length; i++)
                        {
                            naturalElement.rockSprite[i] = (TileBase)EditorGUILayout.ObjectField($"Element {i}",
                                naturalElement.rockSprite[i], typeof(TileBase), false);
                        }
                    }

                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref naturalElement.rockSprite, naturalElement.rockSprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (naturalElement.rockSprite.Length > 0)
                        {
                            Array.Resize(ref naturalElement.rockSprite, naturalElement.rockSprite.Length - 1);
                        }
                    }

                    break;
                

                case NaturalElementType.Iron:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Iron Settings", EditorStyles.boldLabel);
                    // Display and edit the TileBase array
                    EditorGUILayout.LabelField("Sprite Iron");
                    if (naturalElement.ironSprite != null)
                    {
                        for (int i = 0; i < naturalElement.ironSprite.Length; i++)
                        {
                            naturalElement.ironSprite[i] = (TileBase)EditorGUILayout.ObjectField($"Element {i}",
                                naturalElement.ironSprite[i], typeof(TileBase), false);
                        }
                    }

                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref naturalElement.ironSprite, naturalElement.ironSprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (naturalElement.ironSprite.Length > 0)
                        {
                            Array.Resize(ref naturalElement.ironSprite, naturalElement.ironSprite.Length - 1);
                        }
                    }

                    break;
                
                case NaturalElementType.Gold:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Gold Settings", EditorStyles.boldLabel);
                    // Display and edit the TileBase array
                    EditorGUILayout.LabelField("Sprite Gold");
                    if (naturalElement.goldSprite != null)
                    {
                        for (int i = 0; i < naturalElement.goldSprite.Length; i++)
                        {
                            naturalElement.goldSprite[i] = (TileBase)EditorGUILayout.ObjectField($"Element {i}",
                                naturalElement.goldSprite[i], typeof(TileBase), false);
                        }
                    }

                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref naturalElement.goldSprite, naturalElement.goldSprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (naturalElement.goldSprite.Length > 0)
                        {
                            Array.Resize(ref naturalElement.goldSprite, naturalElement.goldSprite.Length - 1);
                        }
                    }

                    break;
                
                case NaturalElementType.Diamond:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Diamond Settings", EditorStyles.boldLabel);
                    // Display and edit the TileBase array
                    EditorGUILayout.LabelField("Sprite Diamond");
                    if (naturalElement.diamondSprite != null)
                    {
                        for (int i = 0; i < naturalElement.diamondSprite.Length; i++)
                        {
                            naturalElement.diamondSprite[i] = (TileBase)EditorGUILayout.ObjectField($"Element {i}",
                                naturalElement.diamondSprite[i], typeof(TileBase), false);
                        }
                    }

                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref naturalElement.diamondSprite, naturalElement.diamondSprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (naturalElement.diamondSprite.Length > 0)
                        {
                            Array.Resize(ref naturalElement.diamondSprite, naturalElement.diamondSprite.Length - 1);
                        }
                    }

                    break;
                
                case NaturalElementType.BerryBush:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("🍓 Berry Settings", EditorStyles.boldLabel);
                    // Display and edit the TileBase array
                    EditorGUILayout.LabelField("Sprite Berry");
                    if (naturalElement.berrySprite != null)
                    {
                        for (int i = 0; i < naturalElement.berrySprite.Length; i++)
                        {
                            naturalElement.berrySprite[i] = (TileBase)EditorGUILayout.ObjectField($"Element {i}",
                                naturalElement.berrySprite[i], typeof(TileBase), false);
                        }
                    }

                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref naturalElement.berrySprite, naturalElement.berrySprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (naturalElement.berrySprite.Length > 0)
                        {
                            Array.Resize(ref naturalElement.berrySprite, naturalElement.berrySprite.Length - 1);
                        }
                    }

                    break;
                case NaturalElementType.Wheat:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("🌾 Wheat Settings", EditorStyles.boldLabel);
                    // Display and edit the TileBase array
                    EditorGUILayout.LabelField("Sprite Wheat");
                    if (naturalElement.wheatSprite != null)
                    {
                        for (int i = 0; i < naturalElement.wheatSprite.Length; i++)
                        {
                            naturalElement.wheatSprite[i] = (TileBase)EditorGUILayout.ObjectField($"Element {i}",
                                naturalElement.wheatSprite[i], typeof(TileBase), false);
                        }
                    }

                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref naturalElement.wheatSprite, naturalElement.wheatSprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (naturalElement.wheatSprite.Length > 0)
                        {
                            Array.Resize(ref naturalElement.wheatSprite, naturalElement.wheatSprite.Length - 1);
                        }
                    }
                    break;
            }
            // Sauvegarder les changements
            if (GUI.changed)
            {
                EditorUtility.SetDirty(naturalElement);
                EditorUtility.SetDirty(target);
                AssetDatabase.SaveAssets();
            }
        }
    }
}