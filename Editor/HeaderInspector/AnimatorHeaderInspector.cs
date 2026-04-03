using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace GameEditor
{
    internal class AnimatorHeaderInspector : IHeaderInspector
    {
        private class NewAnimClip
        {
            public AnimationClip clip;
            public string name = "newClip";
        }

        private Object animatorController;
        private List<AnimationClip> animationClips = new List<AnimationClip>();
        private List<AnimationClip> delAnimationClips = new List<AnimationClip>();
        private List<NewAnimClip> newAnimationClips = new List<NewAnimClip>();
        private Vector2 scroll;

        public void OnStart(Object target)
        {
            animatorController = target;
            ResetClipList();
        }

        public void OnHeaderGUI()
        {
            EUIContent.DrawHorLine(2);
            DrawContent();
        }
        private void DrawContent()
        {
            scroll = GUILayout.BeginScrollView(scroll);
            int index = 1;
            AnimationClip delClip = null;
            foreach (var clip in animationClips)
            {
                if (DrawAnimationClip(clip, index++))
                {
                    delAnimationClips.Add(clip);
                    delClip = clip;
                }
            }
            if (delClip) animationClips.Remove(delClip);

            index = 0;
            int delIndex = -1;
            foreach (var clip in newAnimationClips)
            {
                if (DrawNewAnimationClip(clip)) delIndex = index;
                index++;
            }
            if (delIndex != -1) newAnimationClips.RemoveAt(delIndex);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(EUIContent.Add, GUILayout.Width(45))) newAnimationClips.Add(new NewAnimClip());
            if (GUILayout.Button("Save", GUILayout.Width(50))) Save();
            GUILayout.EndHorizontal();
            GUILayout.EndScrollView();
        }

        private void ResetClipList()
        {
            animationClips = new List<AnimationClip>();
            delAnimationClips = new List<AnimationClip>();
            newAnimationClips = new List<NewAnimClip>();
            if (!animatorController) return;
            AnimatorController actrl = animatorController as AnimatorController;
            if (!actrl) return;
            var objs = AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(actrl));
            foreach (var obj in objs)
            {
                var clip = obj as AnimationClip;
                if (clip)
                {
                    if (!animationClips.Contains(clip)) animationClips.Add(clip);
                }
            }
        }

        private bool DrawAnimationClip(AnimationClip clip, int index)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label($"{index}.", GUILayout.Width(20));
            EditorGUILayout.ObjectField(clip, typeof(AnimationClip), true);
            bool del = GUILayout.Button(EUIContent.Sub, GUILayout.Width(30));
            GUILayout.EndHorizontal();
            return del;
        }

        private bool DrawNewAnimationClip(NewAnimClip anim)
        {
            EUIContent.DrawHorLine(2);
            GUILayout.BeginHorizontal(EUIContent.SelectItem);
            GUILayout.Label("", GUILayout.Width(20));
            anim.clip = EditorGUILayout.ObjectField(anim.clip, typeof(AnimationClip), true) as AnimationClip;
            if (!anim.clip)
                anim.name = GUILayout.TextField(anim.name);
            bool del = GUILayout.Button(EUIContent.Sub, GUILayout.Width(30));
            GUILayout.EndHorizontal();
            return del;
        }

        private void Save()
        {
            if (!animatorController) return;

            foreach (var delClip in delAnimationClips)
            {
                if (delClip)
                {
                    AssetDatabase.RemoveObjectFromAsset(delClip);
                    //AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(delClip));
                }
            }

            foreach (var newAnim in newAnimationClips)
            {
                if (newAnim.clip)
                {
                    var clip = Object.Instantiate(newAnim.clip);
                    clip.name = newAnim.clip.name;
                    AssetDatabase.AddObjectToAsset(clip, animatorController);
                }
                else
                {
                    AnimationClip clip = new AnimationClip();
                    clip.name = newAnim.name;
                    AssetDatabase.AddObjectToAsset(clip, animatorController);
                }
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}
