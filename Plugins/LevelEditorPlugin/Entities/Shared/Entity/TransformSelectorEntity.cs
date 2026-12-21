using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "TransformSelectorEntityData")]
	public class TransformSelectorEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TransformSelector";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("In1", Direction.In),
				new ConnectionDesc("In2", Direction.In),
				new ConnectionDesc("Selection", Direction.In),
				new ConnectionDesc("Out", Direction.Out)
			};
		}

		public TransformSelectorEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

