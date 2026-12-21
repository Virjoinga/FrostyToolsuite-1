using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "MixerEntityData")]
	public class MixerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Mixer";

		public MixerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

