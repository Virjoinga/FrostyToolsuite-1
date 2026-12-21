using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PlayVFXEntityData")]
	public class PlayVFXEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlayVFX";

		public PlayVFXEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

