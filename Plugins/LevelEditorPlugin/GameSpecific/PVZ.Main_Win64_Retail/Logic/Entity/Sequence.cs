using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SequenceData")]
	public class Sequence : SequenceEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Sequence";
		public override dynamic Realm => Data.Realm;

		public Sequence(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

