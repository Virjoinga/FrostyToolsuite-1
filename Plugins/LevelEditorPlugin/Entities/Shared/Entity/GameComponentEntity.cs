using LevelEditorPlugin.Library;
using LevelEditorPlugin.Editors;
using LevelEditorPlugin.Managers;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "GameComponentEntityData")]
	public class GameComponentEntity : ComponentEntity
	{
		public new dynamic Data => data;

		//protected List<Assets.Asset> additionalAssets = new List<Assets.Asset>();

		public GameComponentEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

