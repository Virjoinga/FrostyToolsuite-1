using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoundHdrEntityData")]
	public class SoundHdrEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoundHdr";

		public SoundHdrEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

