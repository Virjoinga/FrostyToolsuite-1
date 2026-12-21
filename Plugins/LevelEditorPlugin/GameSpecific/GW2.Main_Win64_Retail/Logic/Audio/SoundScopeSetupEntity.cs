using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SoundScopeSetupEntityData")]
	public class SoundScopeSetupEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoundScopeSetup";

		public SoundScopeSetupEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

