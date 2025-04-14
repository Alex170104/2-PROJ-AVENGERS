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

                case NaturalElementType.Water:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("💧 Water Settings", EditorStyles.boldLabel);
                    // Display and edit the TileBase array
                    EditorGUILayout.LabelField("Sprite Water");
                    if (naturalElement.waterSprite != null)
                    {
                        for (int i = 0; i < naturalElement.waterSprite.Length; i++)
                        {
                            naturalElement.waterSprite[i] = (TileBase)EditorGUILayout.ObjectField($"Element {i}",
                                naturalElement.waterSprite[i], typeof(TileBase), false);
                        }
                    }

                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref naturalElement.waterSprite, naturalElement.waterSprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (naturalElement.waterSprite.Length > 0)
                        {
                            Array.Resize(ref naturalElement.waterSprite, naturalElement.waterSprite.Length - 1);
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