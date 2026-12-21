using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "IrReverbEntityData")]
	public class IrReverbEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "IrReverb";

		public IrReverbEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

