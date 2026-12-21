using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoundAreaEntityData")]
	public class SoundAreaEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoundArea";

		public SoundAreaEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

