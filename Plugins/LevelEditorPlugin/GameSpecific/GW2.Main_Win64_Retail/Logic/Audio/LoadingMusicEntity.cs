using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LoadingMusicEntityData")]
	public class LoadingMusicEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "LoadingMusic";

		public LoadingMusicEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

