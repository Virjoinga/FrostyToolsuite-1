using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoundMasterEntityData")]
	public class SoundMasterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoundMaster";

		public SoundMasterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

